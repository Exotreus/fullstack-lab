namespace ShippingQuote.Api.Services;

public class ShippingQuoteService {
    private readonly IShippingRateProvider _shippingRateProvider;

    public ShippingQuoteService(IShippingRateProvider shippingRateProvider) {
        _shippingRateProvider = shippingRateProvider;
    }

    public decimal CalculatePrice(decimal baseFee, decimal weight) {
        if (baseFee < 0 || weight < 0) {
            throw new ArgumentOutOfRangeException();
        }

        decimal rate = _shippingRateProvider.GetRate();

        return baseFee + (rate * weight);
    }

    public decimal GetRate() {
        return _shippingRateProvider.GetRate();
    }
}
