
using Shipment_Simple.Models;

namespace Shipment_Simple.Services;

public interface IShippingCarrier
{
    string Code { get; }
    string Name { get; }

    List<ShippingOption> SupportedOptions { get; }

    decimal CalculatePrice(Parcel parcel);
}
