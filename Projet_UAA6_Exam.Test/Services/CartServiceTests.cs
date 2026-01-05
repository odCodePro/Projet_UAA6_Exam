using Projet_UAA6_Exam.BusinessExceptions;
using Projet_UAA6_Exam.Models;
using Projet_UAA6_Exam.Services;

namespace Projet_UAA6_Exam.Test.Services
{
    public class CartServiceTests
    {
        // ========================================================================
        // TESTS D'AJOUT
        // ========================================================================

        [Fact]
        public void AddProduct_NewItem_ShouldAddItToCart()
        {
            // Arrange
            CartService service = new CartService();
            Product inputProduct = new Product() { Id = 1, Name = "Laptop", Price = 1000 };

            // Act
            service.AddProduct(inputProduct, 1);

            // Assert
            Assert.Single(service.Items);

            Product expectedProduct = new Product() { Id = 1, Name = "Laptop", Price = 1000 };
            CartItem actualItem = service.Items[0];
            Assert.Equivalent(expectedProduct, actualItem.Product);
            Assert.Equal(1, actualItem.Quantity);
        }

        [Fact]
        public void AddProduct_ExistingItem_ShouldIncrementQuantity()
        {
            // Arrange
            CartService service = new CartService();
            Product product = new Product() { Id = 1, Name = "Mouse", Price = 20 };
            service.AddProduct(product, 2);

            // Act
            service.AddProduct(product, 3);

            // Assert
            Assert.Single(service.Items);
            Assert.Equal(5, service.Items[0].Quantity);
        }

        [Fact]
        public void AddProduct_NegativeOrZeroQuantity_ShouldThrowArgumentException()
        {
            // Arrange
            CartService service = new CartService();
            Product product = new Product() { Id = 1, Name = "Error", Price = 10 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => service.AddProduct(product, 0));
            Assert.Throws<ArgumentException>(() => service.AddProduct(product, -5));
        }

        // ========================================================================
        // TESTS DE SUPPRESSION
        // ========================================================================

        [Fact]
        public void RemoveProduct_PartialQuantity_ShouldDecreaseQuantity()
        {
            // Arrange
            CartService service = new CartService();
            Product product = new Product() { Id = 1, Name = "Screen", Price = 150 };
            service.AddProduct(product, 5);

            // Act
            service.RemoveProduct(product, 2);

            // Assert
            CartItem item = service.Items[0];
            Assert.Equal(3, item.Quantity);
        }

        [Fact]
        public void RemoveProduct_FullQuantity_ShouldRemoveItemFromCart()
        {
            // Arrange
            CartService service = new CartService();
            Product product = new Product() { Id = 1, Name = "Screen", Price = 150 };
            service.AddProduct(product, 2);

            // Act
            service.RemoveProduct(product, 2);

            // Assert
            Assert.Empty(service.Items);
        }

        [Fact]
        public void RemoveProduct_MoreThanAvailable_ShouldRemoveItemFromCart()
        {
            // Arrange
            CartService service = new CartService();
            Product product = new Product() { Id = 1, Name = "Screen", Price = 150 };
            service.AddProduct(product, 2);

            // Act
            service.RemoveProduct(product, 10);

            // Assert
            Assert.Empty(service.Items);
        }

        [Fact]
        public void RemoveProduct_ProductNotInCart_ShouldThrowProductNotFoundException()
        {
            // Arrange
            CartService service = new CartService();
            Product productInCart = new Product() { Id = 1, Name = "A", Price = 10 };
            Product productNotInCart = new Product() { Id = 2, Name = "B", Price = 20 };

            service.AddProduct(productInCart, 1);

            // Act & Assert
            Assert.Throws<ProductNotFoundException>(() => service.RemoveProduct(productNotInCart, 1));
        }

        // ========================================================================
        // TEST DU TOTAL
        // ========================================================================

        [Fact]
        public void GetTotalPrice_ShouldReturnSumOfPriceTimesQuantity()
        {
            // Arrange
            CartService service = new CartService();
            Product p1 = new Product() { Id = 1, Name = "A", Price = 10.0 };
            Product p2 = new Product() { Id = 2, Name = "B", Price = 5.5 };

            service.AddProduct(p1, 2);
            service.AddProduct(p2, 3);

            double expected = 36.5;

            // Act
            double actual = service.GetTotalPrice();

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetTotalPrice_EmptyCart_ShouldReturnZero()
        {
            CartService service = new CartService();
            Assert.Equal(0, service.GetTotalPrice());
        }
    }
}
