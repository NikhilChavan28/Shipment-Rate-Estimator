
using Shipment_Simple.Models;

namespace Shipment_Simple.Services;

public class ZoneExpress : IShippingCarrier
{
    public string Code => "ZONE";
    public string Name => "ZoneExpress";

    public List<ShippingOption> SupportedOptions { get; } = new()
    {
        ShippingOption.ExpressHandling,
        ShippingOption.FragilePacking
    };

    public decimal CalculatePrice(Parcel parcel)
    {
        string pin = parcel.DestinationPostalCode[..1];

        decimal price = 80;

        if (pin == "4")
        {
            price = 45;
        }
        else if (pin == "5")
        {
            price = 60;
        }

        if (price < 75)
        {
            price = 75;
        }

        foreach (var option in parcel.Options)
        {
            if (option == ShippingOption.ExpressHandling)
            {
                price = price * 1.20m;
            }

            if (option == ShippingOption.FragilePacking)
            {
                price += 35;
            }
        }

        price = price * 1.05m;

        return decimal.Round(price, 2, MidpointRounding.AwayFromZero);
    }
}
