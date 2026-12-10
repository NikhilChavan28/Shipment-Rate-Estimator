
namespace Shipment_Simple.Models;

public class ShippingQuote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CarrierCode { get; set; } = "";
    public string CarrierName { get; set; } = "";
    public decimal BasePrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Parcel Parcel { get; set; } = new();
    public bool IsBooked { get; set; }
}
