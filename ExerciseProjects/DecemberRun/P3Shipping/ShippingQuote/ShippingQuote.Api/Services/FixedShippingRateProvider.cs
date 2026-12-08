namespace ShippingQuote.Api.Services {
    public class FixedShippingRateProvider : IShippingRateProvider {
        private const decimal fixedRate = 7;

        public decimal GetRate() {
            return fixedRate;
        }
    }
}
