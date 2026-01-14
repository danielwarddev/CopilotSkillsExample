using AutoFixture;
using NSubstitute;
using AwesomeAssertions;

namespace MyApp.UnitTests;

public class OrderServiceTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public void GivenValidCoupon_WhenApplyingDiscount_ThenReducesTotal()
    {
        var discountService = Substitute.For<IDiscountService>();
        discountService.GetDiscountPercent("SAVE20").Returns(0.20m);
        var sut = new OrderService(discountService);

        var result = sut.ApplyDiscount(100m, "SAVE20");

        result.Should().Be(80m);
    }

    [Fact]
    public void GivenValidCoupon_WhenApplyingDiscount_ThenCallsDiscountService()
    {
        var discountService = Substitute.For<IDiscountService>();
        discountService.GetDiscountPercent("HALF").Returns(0.50m);
        var sut = new OrderService(discountService);

        sut.ApplyDiscount(200m, "HALF");

        discountService.Received(1).GetDiscountPercent("HALF");
    }

    [Fact]
    public void GivenNullCouponCode_WhenApplyingDiscount_ThenReturnsOriginalTotal()
    {
        var discountService = Substitute.For<IDiscountService>();
        var sut = new OrderService(discountService);
        var total = Math.Abs(_fixture.Create<decimal>());

        var result = sut.ApplyDiscount(total, null);

        result.Should().Be(total);
    }

    [Fact]
    public void GivenEmptyCouponCode_WhenApplyingDiscount_ThenReturnsOriginalTotal()
    {
        var discountService = Substitute.For<IDiscountService>();
        var sut = new OrderService(discountService);
        var total = Math.Abs(_fixture.Create<decimal>());

        var result = sut.ApplyDiscount(total, string.Empty);

        result.Should().Be(total);
    }

    [Fact]
    public void GivenNegativeTotal_WhenApplyingDiscount_ThenReturnsZero()
    {
        var discountService = Substitute.For<IDiscountService>();
        var sut = new OrderService(discountService);

        var result = sut.ApplyDiscount(-10m, "SAVE10");

        result.Should().Be(0m);
    }

    [Fact]
    public void GivenZeroTotal_WhenApplyingDiscount_ThenReturnsZero()
    {
        var discountService = Substitute.For<IDiscountService>();
        discountService.GetDiscountPercent("SAVE10").Returns(0.10m);
        var sut = new OrderService(discountService);

        var result = sut.ApplyDiscount(0m, "SAVE10");

        result.Should().Be(0m);
    }

    [Fact]
    public void GivenFullDiscount_WhenApplyingDiscount_ThenReturnsZero()
    {
        var discountService = Substitute.For<IDiscountService>();
        discountService.GetDiscountPercent("FREE").Returns(1.0m);
        var sut = new OrderService(discountService);

        var result = sut.ApplyDiscount(100m, "FREE");

        result.Should().Be(0m);
    }

    [Fact]
    public void GivenNoDiscount_WhenApplyingDiscount_ThenReturnsOriginalTotal()
    {
        var discountService = Substitute.For<IDiscountService>();
        discountService.GetDiscountPercent("NODISCOUNT").Returns(0m);
        var sut = new OrderService(discountService);

        var result = sut.ApplyDiscount(100m, "NODISCOUNT");

        result.Should().Be(100m);
    }
}
