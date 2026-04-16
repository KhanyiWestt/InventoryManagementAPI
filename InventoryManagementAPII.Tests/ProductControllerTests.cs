using Microsoft.AspNetCore.Mvc;
using Moq;
using InventoryManagementAPI.Controllers;
using InventoryManagementAPI.Models;
using InventoryManagementAPI.Repositories;

namespace InventoryManagementAPI.Tests
{
    public class ProductControllerTests
    {
        [Fact]
        public async Task GetProduct_ReturnsNotFound_WhenProductDoesNotExist()
        {
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(repo => repo.GetProductById(1)).ReturnsAsync((Product)null);

            var controller = new ProductController(mockRepo.Object);
            var result = await controller.GetProduct(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
