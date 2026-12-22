using System.Text.Json.Serialization;
using BeerSolutions.Apaczka.Serialization;

namespace BeerSolutions.Apaczka.Requests;

/// <summary>
/// The date and hours apply to <see cref="PickupType.Courier"/>; <see cref="IApaczkaClient.GetPickupHoursAsync"/>
/// lists the available slots.
/// </summary>
public sealed class Pickup
{
    public required PickupType Type { get; init; }

    public DateOnly? Date { get; init; }

    [JsonConverter(typeof(HourMinuteConverter))]
    public TimeOnly? HoursFrom { get; init; }

    [JsonConverter(typeof(HourMinuteConverter))]
    public TimeOnly? HoursTo { get; init; }
}
