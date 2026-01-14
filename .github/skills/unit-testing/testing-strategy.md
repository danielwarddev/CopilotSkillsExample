# Unit Testing Strategy

## Process

1. Analyze the code to understand:
    - What class/method is being tested
    - What dependencies need mocking
    - What are the meaningful test cases (happy path, edge cases, errors)
2. Generate tests following the conventions found below
3. Each test should be focused on one behavior

## Test Structure

Use the **Arrange, Act, Assert** pattern without inline comments. The structure should be self-evident through whitespace separation:

```csharp
[Fact]
public void GivenValidCoupon_WhenApplyingDiscount_ThenReducesTotal()
{
    var discountService = Substitute.For<IDiscountService>();
    discountService.GetDiscountPercent("SAVE20").Returns(0.20m);
    var sut = new OrderService(discountService);

    var result = sut.ApplyDiscount(100m, "SAVE20");

    result.Should().Be(80m);
}
```

## Naming Convention

Use **BDD-style names** following the Given/When/Then pattern:

```
GivenCondition_WhenAction_ThenExpectedResult
```

Examples:

-   `GivenNullCouponCode_WhenApplyingDiscount_ThenReturnsOriginalTotal`
-   `GivenNegativeTotal_WhenApplyingDiscount_ThenThrowsArgumentException`
-   `GivenValidCoupon_WhenApplyingDiscount_ThenCallsDiscountService`

## Mocking with NSubstitute

Use **NSubstitute** for mocking external dependencies:

```csharp
var discountService = Substitute.For<IDiscountService>();
discountService.GetDiscountPercent(Arg.Any<string>()).Returns(0.10m);
```

Verify interactions when behavior matters:

```csharp
discountService.Received(1).GetDiscountPercent("SAVE10");
```

## Test Data with AutoFixture

Use **AutoFixture** to generate arbitrary test data, reducing boilerplate and avoiding magic values:

```csharp
var fixture = new Fixture();
var total = fixture.Create<decimal>();
var couponCode = fixture.Create<string>();
```

For constrained data, customize the fixture:

```csharp
var fixture = new Fixture();
var positiveTotal = Math.Abs(fixture.Create<decimal>());
```

## Assertions with AwesomeAssertions

Use **AwesomeAssertions** for fluent, readable assertions:

```csharp
result.Should().Be(80m);
result.Should().BeGreaterThan(0);
result.Should().BeInRange(0, 100);
```

For exception testing:

```csharp
var act = () => sut.ApplyDiscount(-10m, "SAVE10");

act.Should().Throw<ArgumentException>()
    .WithParameterName("total");
```

## Complete Example

```csharp
public class OrderServiceTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public void GivenValidCoupon_WhenApplyingDiscount_ThenReducesTotal()
    {
        var discountService = Substitute.For<IDiscountService>();
        discountService.GetDiscountPercent("HALF").Returns(0.50m);
        var sut = new OrderService(discountService);

        var result = sut.ApplyDiscount(200m, "HALF");

        result.Should().Be(100m);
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
    public void GivenNegativeTotal_WhenApplyingDiscount_ThenThrowsArgumentException()
    {
        var discountService = Substitute.For<IDiscountService>();
        var sut = new OrderService(discountService);

        var act = () => sut.ApplyDiscount(-1m, "SAVE10");

        act.Should().Throw<ArgumentException>()
            .WithParameterName("total");
    }

    [Fact]
    public void GivenNullDiscountService_WhenConstructing_ThenThrowsArgumentNullException()
    {
        var act = () => new OrderService(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("discountService");
    }
}
```
