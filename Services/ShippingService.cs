
using Shipment_Simple.Models;

namespace Shipment_Simple.Services;

public class ShippingService
{
    private readonly List<IShippingCarrier> carriers;
    private readonly List<ShippingQuote> quotes = new();
    private readonly List<Shipment> shipments = new();

    public ShippingService(IEnumerable<IShippingCarrier> carrierList)
    {
        carriers = carrierList.ToList();
    }

    private Parcel CopyParcel(Parcel p)
    {
        var copy = new Parcel();

        copy.WeightKg = p.WeightKg;
        copy.LengthCm = p.LengthCm;
        copy.WidthCm = p.WidthCm;
        copy.HeightCm = p.HeightCm;
        copy.DestinationPostalCode = p.DestinationPostalCode;
        copy.Options = p.Options?.ToList() ?? new List<ShippingOption>();

        return copy;
    }

    public List<ShippingQuote> GetQuotes(Parcel parcel)
    {
        var result = new List<ShippingQuote>();

        foreach (var c in carriers)
        {
            var price = c.CalculatePrice(parcel);

            var q = new ShippingQuote
            {
                CarrierCode = c.Code,
                CarrierName = c.Name,
                BasePrice = price,
                TotalPrice = price,
                Parcel = CopyParcel(parcel),
                CreatedAt = DateTime.UtcNow
            };

            result.Add(q);
            quotes.Add(q);
        }

        return result;
    }

    public Shipment BookQuote(Guid id)
    {
        var q = quotes.FirstOrDefault(x => x.Id == id);

        if (q == null)
            throw new InvalidOperationException("Quote not found");

        if (q.IsBooked)
            throw new InvalidOperationException("Quote already booked");

        var s = new Shipment
        {
            QuoteId = q.Id,
            CarrierCode = q.CarrierCode,
            CarrierName = q.CarrierName,
            Price = q.TotalPrice,
            Parcel = CopyParcel(q.Parcel),
            BookedAt = DateTime.UtcNow
        };

        q.IsBooked = true;
        shipments.Add(s);

        return s;
    }

    public List<Shipment> GetShipments()
    {
        return shipments.ToList();
    }

    public Shipment? GetShipment(Guid id)
    {
        return shipments.FirstOrDefault(x => x.Id == id);
    }

    public void ChangeShipmentStatus(Guid id, ShipmentStatus status)
    {
        var s = GetShipment(id);

        if (s == null)
            throw new InvalidOperationException("Shipment not found");

        if (!s.ChangeStatus(status))
            throw new InvalidOperationException("Invalid shipment status change");
    }

    public List<(string CarrierCode, string CarrierName, decimal TotalSpend)>
        GetSpendReport(DateTime startDate, DateTime endDate)
    {
        if (startDate.Date > endDate.Date)
            throw new ArgumentException("Invalid date range");

        return shipments
            .Where(x => x.BookedAt.Date >= startDate.Date &&
                        x.BookedAt.Date <= endDate.Date)
            .GroupBy(x => new { x.CarrierCode, x.CarrierName })
            .Select(x => (
                x.Key.CarrierCode,
                x.Key.CarrierName,
                x.Sum(s => s.Price)
            ))
            .ToList();
    }
}
