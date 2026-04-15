using Xunit;
using ProductosApi.Domain.Entities;

namespace ProductosApi.Tests
{
    public class ProductTests
    {
        [Fact]
        public void FinalPrice_ShouldApplyDiscountCorrectly()
        {
            // Arrange
            var product = new Product
            {
                Price = 100,
                Discount = 20 // 20%
            };

            // Act
            var finalPrice = product.FinalPrice;

            // Assert
            Assert.Equal(80, finalPrice);
        }

        [Fact]
        public void StatusName_ShouldReturnActive_WhenStatusIs1()
        {
            // Arrange
            var product = new Product { Status = 1 };

            // Act
            var statusName = product.StatusName;

            // Assert
            Assert.Equal("Active", statusName);
        }

        [Fact]
        public void StatusName_ShouldReturnInactive_WhenStatusIs0()
        {
            // Arrange
            var product = new Product { Status = 0 };

            // Act
            var statusName = product.StatusName;

            // Assert
            Assert.Equal("Inactive", statusName);
        }
    }
}
