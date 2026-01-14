namespace MyApp;

public interface IDiscountService
{
    decimal GetDiscountPercent(string couponCode);
}

public class OrderService
{
    private readonly IDiscountService _discountService;

    public OrderService(IDiscountService discountService)
    {
        _discountService = discountService;
    }

    public decimal ApplyDiscount(decimal total, string? couponCode)
    {
        if (total < 0)
            return 0;

        if (string.IsNullOrEmpty(couponCode))
            return total;

        var discountPercent = _discountService.GetDiscountPercent(couponCode);
        return total * (1 - discountPercent);
    }
}
