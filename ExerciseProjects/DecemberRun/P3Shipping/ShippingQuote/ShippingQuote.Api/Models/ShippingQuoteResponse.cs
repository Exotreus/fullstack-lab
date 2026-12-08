namespace ShippingQuote.Api.Models {
    public class ShippingQuoteResponse {
        public decimal BasePrice { get; set; }
        public decimal Weight { get; set; }
        public decimal Rate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
