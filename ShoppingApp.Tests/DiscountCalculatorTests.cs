using System;
using ShoppingApp;
using Xunit;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();

        // 1. Standard Discount
        [Fact]
        public void StandardDiscount_Returns900()
        {
            decimal result = calculator.CalculateFinalPrice(1000m, 10m);

            Assert.Equal(900m, result);
        }

        // 2. Zero Discount
        [Fact]
        public void ZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000m, 0m);

            Assert.Equal(1000m, result);
        }

        // 3. Invalid Discount Exception
        [Fact]
        public void DiscountAbove100_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000m, 120m));
        }

        // 4. Negative Price Exception
        [Fact]
        public void NegativePriceThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-100m, 10m));
        }
    }
}