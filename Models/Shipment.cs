
namespace Shipment_Simple.Models;

public class Shipment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuoteId { get; set; }
    public string CarrierCode { get; set; } = "";
    public string CarrierName { get; set; } = "";
    public decimal Price { get; set; }
    public Parcel Parcel { get; set; } = new();
    public ShipmentStatus Status { get; private set; } = ShipmentStatus.Booked;
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;

    public bool ChangeStatus(ShipmentStatus status)
    {
        if (Status == ShipmentStatus.Booked)
        {
            if (status == ShipmentStatus.Dispatched ||
                status == ShipmentStatus.Cancelled)
            {
                Status = status;
                return true;
            }
        }
        else if (Status == ShipmentStatus.Dispatched)
        {
            if (status == ShipmentStatus.Delivered)
            {
                Status = status;
                return true;
            }
        }

        return false;
    }
}
