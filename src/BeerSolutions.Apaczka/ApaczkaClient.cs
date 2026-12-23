using System.Globalization;
using System.Net;
using System.Text.Json;
using BeerSolutions.Apaczka.Requests;
using BeerSolutions.Apaczka.Responses;
using BeerSolutions.Apaczka.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BeerSolutions.Apaczka;

internal sealed class ApaczkaClient : IApaczkaClient
{
    private const int SuccessStatus = 200;
    private const int MaxOrdersPerPage = 25;

    // The API accepts at most 15 minutes; the margin covers a local clock that runs fast.
    private static readonly TimeSpan SignatureLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(500);

    private readonly HttpClient _httpClient;
    private readonly ApaczkaOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger _logger;

    public ApaczkaClient(
        HttpClient httpClient,
        IOptions<ApaczkaOptions> options,
        TimeProvider timeProvider,
        ILogger logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public Task<ServiceStructure> GetServiceStructureAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<ServiceStructure>(new Endpoint("service_structure/"), new { }, cancellationToken);

    public async Task<IReadOnlyList<AccessPoint>> GetPointsAsync(
        string type,
        string? countryCode = null,
        string? subtype = null,
        CancellationToken cancellationToken = default)
    {
        var endpoint = new Endpoint("points/{type}/", PathSegment(type, nameof(type)));
        var payload = new { CountryCode = countryCode, Subtype = subtype };
        var response = await ReadAsync<PointsResponse>(endpoint, payload, cancellationToken);
        return response.Points;
    }

    public Task<OrderValuation> ValuateOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ReadAsync<OrderValuation>(new Endpoint("order_valuation/"), new { Order = order }, cancellationToken);
    }

    public async Task<OrderDetails> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.ServiceId is null)
        {
            throw new ArgumentException("ServiceId is required to send an order.", nameof(order));
        }

        var response = await WriteAsync<OrderResponse>(
            new Endpoint("order_send/"),
            new { Order = order },
            cancellationToken);
        return response.Order;
    }

    public async Task<IReadOnlyList<OrderSummary>> GetOrdersAsync(
        int page = 1,
        int limit = MaxOrdersPerPage,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(limit, MaxOrdersPerPage);

        var endpoint = new Endpoint("orders/");
        var response = await ReadAsync<JsonElement>(endpoint, new { Page = page, Limit = limit }, cancellationToken);
        var isEmptyPage = response.ValueKind == JsonValueKind.Array && response.GetArrayLength() == 0;
        return isEmptyPage ? [] : Deserialize<OrdersResponse>(endpoint, response).Orders;
    }

    public async Task<OrderDetails> GetOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var response = await ReadAsync<OrderResponse>(
            new Endpoint("order/{id}/", PathSegment(orderId)),
            new { },
            cancellationToken);
        return response.Order;
    }

    public Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default) =>
        SendOnceAsync(new Endpoint("cancel_order/{id}/", PathSegment(orderId)), Serialize(new { }), cancellationToken);

    public async Task<string?> GetDispatchCodeAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var response = await ReadAsync<DispatchCodeResponse>(
            new Endpoint("dispatch_code/{id}/", PathSegment(orderId)),
            new { },
            cancellationToken);
        return string.IsNullOrEmpty(response.DispatchCode) ? null : response.DispatchCode;
    }

    public async Task<Waybill> GetWaybillAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var endpoint = new Endpoint("waybill/{id}/", PathSegment(orderId));
        var waybill = await ReadAsync<Waybill>(endpoint, new { }, cancellationToken);
        if (waybill.Type != "custom")
        {
            ThrowIfEmpty(endpoint, waybill.Content, "$.waybill");
        }

        return waybill;
    }

    public async Task<byte[]> GetTurnInAsync(
        IReadOnlyCollection<int> orderIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderIds);
        if (orderIds.Count == 0)
        {
            throw new ArgumentException("At least one order ID is required.", nameof(orderIds));
        }

        var endpoint = new Endpoint("turn_in/");
        var response = await WriteAsync<TurnInResponse>(endpoint, new { OrderIds = orderIds }, cancellationToken);
        ThrowIfEmpty(endpoint, response.TurnIn, "$.turn_in");
        return response.TurnIn;
    }

    public Task<ShipmentTracking> GetTrackingAsync(
        string waybillNumber,
        CancellationToken cancellationToken = default) =>
        ReadAsync<ShipmentTracking>(
            new Endpoint("tracking/{waybill}/", PathSegment(waybillNumber, nameof(waybillNumber))),
            new { },
            cancellationToken);

    public Task<PickupHours> GetPickupHoursAsync(
        string postalCode,
        int? serviceId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(postalCode);
        return ReadAsync<PickupHours>(
            new Endpoint("pickup_hours/"),
            new { PostalCode = postalCode, ServiceId = serviceId },
            cancellationToken);
    }

    public Task<CustomerProfile> GetMeAsync(CancellationToken cancellationToken = default) =>
        ReadAsync<CustomerProfile>(new Endpoint("me/"), new { }, cancellationToken);

    public Task<RegisteredCustomer> RegisterCustomerAsync(
        CustomerRegistration customer,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return WriteAsync<RegisteredCustomer>(
            new Endpoint("customer_register/"),
            new { Customer = customer },
            cancellationToken);
    }

    public Task ValidateVatIdAsync(string vatId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(vatId);
        return SendOnceAsync(new Endpoint("check_data/"), Serialize(new { VatId = vatId }), cancellationToken);
    }

    private async Task<T> ReadAsync<T>(Endpoint endpoint, object payload, CancellationToken cancellationToken)
    {
        var request = Serialize(payload);
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var response = await SendOnceAsync(endpoint, request, cancellationToken);
                return Deserialize<T>(endpoint, response);
            }
            catch (ApaczkaTransportException exception) when (!exception.IsTimeout && attempt <= _options.ReadRetryCount)
            {
                Log.Retrying(_logger, endpoint.Template, attempt);
                await Task.Delay(RetryDelay * attempt, _timeProvider, cancellationToken);
            }
        }
    }

    private async Task<T> WriteAsync<T>(Endpoint endpoint, object payload, CancellationToken cancellationToken)
    {
        var response = await SendOnceAsync(endpoint, Serialize(payload), cancellationToken);
        return Deserialize<T>(endpoint, response);
    }

    private async Task<JsonElement> SendOnceAsync(
        Endpoint endpoint,
        string request,
        CancellationToken cancellationToken)
    {
        using var content = CreateContent(endpoint.Route, request);
        using var response = await PostAsync(endpoint, content, cancellationToken);
        var envelope = await ReadEnvelopeAsync(endpoint, response, cancellationToken);
        Log.Completed(_logger, endpoint.Template, envelope.Status);

        return envelope.Status == SuccessStatus
            ? envelope.Response
            : throw new ApaczkaApiException(endpoint.Template, envelope.Status, envelope.Message);
    }

    private FormUrlEncodedContent CreateContent(string route, string request)
    {
        var expires = _timeProvider.GetUtcNow().Add(SignatureLifetime).ToUnixTimeSeconds();
        return new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["app_id"] = _options.AppId,
            ["request"] = request,
            ["expires"] = expires.ToString(CultureInfo.InvariantCulture),
            ["signature"] = ApaczkaSignature.ForRequest(_options.AppId, _options.AppSecret, route, request, expires),
        });
    }

    private async Task<HttpResponseMessage> PostAsync(
        Endpoint endpoint,
        HttpContent content,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.PostAsync(new Uri(_options.BaseAddress, endpoint.Route), content, cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException or InvalidDataException)
        {
            throw new ApaczkaTransportException(endpoint.Template, isTimeout: false, exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApaczkaTransportException(endpoint.Template, isTimeout: true, exception);
        }
    }

    private static async Task<Envelope> ReadEnvelopeAsync(
        Endpoint endpoint,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            return await JsonSerializer.DeserializeAsync<Envelope>(stream, ApaczkaJson.Response, cancellationToken)
                ?? throw new ApaczkaResponseException(endpoint.Template, response.StatusCode, "$");
        }
        catch (JsonException exception)
        {
            throw new ApaczkaResponseException(endpoint.Template, response.StatusCode, exception.Path);
        }
    }

    private static T Deserialize<T>(Endpoint endpoint, JsonElement response)
    {
        if (response.ValueKind == JsonValueKind.Undefined)
        {
            throw new ApaczkaResponseException(endpoint.Template, HttpStatusCode.OK, "$.response");
        }

        try
        {
            return response.Deserialize<T>(ApaczkaJson.Response)
                ?? throw new ApaczkaResponseException(endpoint.Template, HttpStatusCode.OK, "$.response");
        }
        catch (JsonException exception)
        {
            throw new ApaczkaResponseException(endpoint.Template, HttpStatusCode.OK, exception.Path);
        }
    }

    private static void ThrowIfEmpty(Endpoint endpoint, byte[] document, string path)
    {
        if (document.Length == 0)
        {
            throw new ApaczkaResponseException(endpoint.Template, HttpStatusCode.OK, path);
        }
    }

    private static string Serialize(object payload) => JsonSerializer.Serialize(payload, ApaczkaJson.Request);

    private static string PathSegment(int orderId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(orderId, 1);
        return orderId.ToString(CultureInfo.InvariantCulture);
    }

    // The signature covers the route, so a segment that needs escaping would be signed differently than it is sent.
    private static string PathSegment(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        var isSafe = value.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_' or '.');
        return isSafe && value is not ("." or "..")
            ? value
            : throw new ArgumentException("Only ASCII letters, digits, '-', '_' and '.' are allowed.", parameterName);
    }
}
