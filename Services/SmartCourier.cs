
using Shipment_Simple.Models;

namespace Shipment_Simple.Services;

public class SmartCourier : IShippingCarrier
{
    public string Code => "SMART";
    public string Name => "SmartCourier";

    public List<ShippingOption> SupportedOptions { get; } = new()
    {
        ShippingOption.Signature,
        ShippingOption.Insurance,
        ShippingOption.FragilePacking
    };

    public decimal CalculatePrice(Parcel parcel)
    {
        decimal actualWeight = parcel.WeightKg;

        decimal volumetricWeight =
            (parcel.LengthCm * parcel.WidthCm * parcel.HeightCm) / 5000m;

        decimal weight = Math.Max(actualWeight, volumetricWeight);

        decimal price = weight * 65;

        if (price < 70)
        {
            price = 70;
        }

        foreach (var option in parcel.Options)
        {
            if (option == ShippingOption.Signature)
            {
                price += 20;
            }

            if (option == ShippingOption.Insurance)
            {
                price = price * 1.02m;
            }

            if (option == ShippingOption.FragilePacking)
            {
                price += 40;
            }
        }

        return decimal.Round(price, 2, MidpointRounding.AwayFromZero);
    }
}
