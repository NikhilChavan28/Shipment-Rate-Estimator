
using Microsoft.AspNetCore.Mvc;
using Shipment_Simple.Models;
using Shipment_Simple.Services;

namespace Shipment_Simple.Controllers;

public class ShippingController : Controller
{
    private readonly ShippingService _service;

    public ShippingController(ShippingService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Quote()
    {
        return View(new Parcel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Quote(Parcel parcel)
    {
        if (!ModelState.IsValid)
        {
            return View(parcel);
        }

        try
        {
            ViewBag.Quotes = _service.GetQuotes(parcel);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
        }

        return View(parcel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Book(Guid quoteId)
    {
        try
        {
            var shipment = _service.BookQuote(quoteId);

            return RedirectToAction("ShipmentDetails",
                new { id = shipment.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Quote");
        }
    }

    [HttpGet]
    public IActionResult Shipments()
    {
        return View(_service.GetShipments());
    }

    [HttpGet]
    public IActionResult ShipmentDetails(Guid id)
    {
        var shipment = _service.GetShipment(id);

        if (shipment == null)
        {
            return NotFound();
        }

        return View(shipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangeStatus(Guid id, ShipmentStatus status)
    {
        try
        {
            _service.ChangeShipmentStatus(id, status);
            TempData["Success"] = "Status updated successfully";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("ShipmentDetails", new { id });
    }

    [HttpGet]
    public IActionResult Report(DateTime? startDate, DateTime? endDate)
    {
        DateTime start = startDate ?? DateTime.Today.AddDays(-30);
        DateTime end = endDate ?? DateTime.Today;

        ViewBag.StartDate = start.ToString("yyyy-MM-dd");
        ViewBag.EndDate = end.ToString("yyyy-MM-dd");

        try
        {
            ViewBag.ReportData = _service.GetSpendReport(start, end);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.ReportData = new List<
                (string CarrierCode, string CarrierName, decimal TotalSpend)>();
        }

        return View();
    }
}
