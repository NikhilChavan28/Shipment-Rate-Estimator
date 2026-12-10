
using System.ComponentModel.DataAnnotations;

namespace Shipment_Simple.Models;

public class Parcel
{
    public int Id { get; set; }

    [Required]
    [Range(0.1, 1000)]
    public decimal WeightKg { get; set; }

    [Required]
    [Range(1, 500)]
    public decimal LengthCm { get; set; }

    [Required]
    [Range(1, 500)]
    public decimal WidthCm { get; set; }

    [Required]
    [Range(1, 500)]
    public decimal HeightCm { get; set; }

    [Required]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Enter a 6-digit PIN code.")]
    public string DestinationPostalCode { get; set; } = "";

    public List<ShippingOption> Options { get; set; } = new();
}



