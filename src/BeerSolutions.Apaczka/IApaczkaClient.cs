using BeerSolutions.Apaczka.Requests;
using BeerSolutions.Apaczka.Responses;

namespace BeerSolutions.Apaczka;

/// <summary>
/// Every method throws <see cref="ApaczkaApiException"/> when the API rejects the request,
/// <see cref="ApaczkaTransportException"/> when no response arrived and <see cref="ApaczkaResponseException"/>
/// when the response could not be understood. After either of the last two, a write may have taken effect.
/// </summary>
public interface IApaczkaClient
{
    /// <summary>Service, option and package type IDs differ between accounts, so read them from here.</summary>
    Task<ServiceStructure> GetServiceStructureAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// A whole network can exceed 20 MB, so cache the result and consider a longer <see cref="ApaczkaOptions.Timeout"/>.
    /// </summary>
    /// <param name="type">One of <see cref="ServiceStructure.PointTypes"/>.</param>
    /// <param name="countryCode">ISO 3166-1 alpha-2.</param>
    /// <param name="subtype">Network within the type.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    Task<IReadOnlyList<AccessPoint>> GetPointsAsync(
        string type,
        string? countryCode = null,
        string? subtype = null,
        CancellationToken cancellationToken = default);

    Task<OrderValuation> ValuateOrderAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a paid order. The call is never retried: after a transport or response error, look the order up with
    /// <see cref="GetOrdersAsync"/> before sending it again.
    /// </summary>
    Task<OrderDetails> SendOrderAsync(Order order, CancellationToken cancellationToken = default);

    /// <param name="page">Starts at 1.</param>
    /// <param name="limit">From 1 to 25.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    Task<IReadOnlyList<OrderSummary>> GetOrdersAsync(
        int page = 1,
        int limit = 25,
        CancellationToken cancellationToken = default);

    Task<OrderDetails> GetOrderAsync(int orderId, CancellationToken cancellationToken = default);

    Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the code for handing the parcel over without a printed label, or null when the carrier did not issue one.
    /// Not available in the sandbox.
    /// </summary>
    Task<string?> GetDispatchCodeAsync(int orderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns empty <see cref="Waybill.Content"/> when <see cref="Waybill.Type"/> is <c>custom</c>.
    /// </summary>
    Task<Waybill> GetWaybillAsync(int orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns the handover protocol as a PDF file.</summary>
    Task<byte[]> GetTurnInAsync(IReadOnlyCollection<int> orderIds, CancellationToken cancellationToken = default);

    /// <summary>Not available in the sandbox.</summary>
    Task<ShipmentTracking> GetTrackingAsync(string waybillNumber, CancellationToken cancellationToken = default);

    /// <param name="postalCode">Postal code of the pickup address.</param>
    /// <param name="serviceId">Limits the result to the carrier of this service. An unknown ID is ignored by the API.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    Task<PickupHours> GetPickupHoursAsync(
        string postalCode,
        int? serviceId = null,
        CancellationToken cancellationToken = default);

    /// <summary>Returns the account profile, which contains personal data. Enabled per account.</summary>
    Task<CustomerProfile> GetMeAsync(CancellationToken cancellationToken = default);

    Task<RegisteredCustomer> RegisterCustomerAsync(
        CustomerRegistration customer,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Completes when the API accepts the VAT ID and throws <see cref="ApaczkaApiException"/> otherwise.
    /// Limited to 100 calls a day.
    /// </summary>
    Task ValidateVatIdAsync(string vatId, CancellationToken cancellationToken = default);
}
