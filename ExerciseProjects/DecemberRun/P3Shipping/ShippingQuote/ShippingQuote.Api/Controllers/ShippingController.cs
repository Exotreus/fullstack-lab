using Microsoft.AspNetCore.Mvc;
using ShippingQuote.Api.Models;
using ShippingQuote.Api.Services;

namespace ShippingQuote.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShippingController : ControllerBase {
    private readonly ShippingQuoteService _shippingQuoteService;

    public ShippingController(ShippingQuoteService shippingQuoteService) {
        _shippingQuoteService = shippingQuoteService;
    }

    [HttpGet("quote")]
    public ActionResult<ShippingQuoteResponse> GetQuote(decimal baseFee, decimal weight) {
        if (baseFee < 0 || weight < 0) {
            return BadRequest("Base fee and weight cannot be negative.");
        }

        try {
            decimal rate = _shippingQuoteService.GetRate();
            decimal totalPrice = _shippingQuoteService.CalculatePrice(baseFee, weight);

            return Ok(new ShippingQuoteResponse {
                BasePrice = baseFee,
                Weight = weight,
                Rate = rate,
                TotalPrice = totalPrice
            });
        }
        catch (ArgumentOutOfRangeException) {
            return BadRequest("Invalid shipping quote parameters.");
        }
    }
}