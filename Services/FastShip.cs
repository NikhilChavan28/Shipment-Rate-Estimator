
using Shipment_Simple.Models;

namespace Shipment_Simple.Services;

public class FastShip : IShippingCarrier
{
    public string Code => "FAST";
    public string Name => "FastShip";

    public List<ShippingOption> SupportedOptions { get; } = new()
    {
        ShippingOption.Signature,
        ShippingOption.ExpressHandling
    };

    public decimal CalculatePrice(Parcel parcel)
    {
        decimal price = parcel.WeightKg * 50;

        if (price < 60)
        {
            price = 60;
        }

        foreach (var option in parcel.Options)
        {
            if (option == ShippingOption.Signature)
            {
                price += 25;
            }

            if (option == ShippingOption.ExpressHandling)
            {
                price = price * 1.30m;
            }
        }

        return decimal.Round(price, 2, MidpointRounding.AwayFromZero);
    }
}
