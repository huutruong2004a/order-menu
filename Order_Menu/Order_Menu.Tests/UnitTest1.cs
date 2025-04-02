using Order_Menu.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using Moq;
using Microsoft.Extensions.Logging;

namespace Order_Menu.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {

    }

    public class HomeControllerTests
    {
        [Fact]
        public void Index_Returns_ViewResult()
        {
            // Tạo mock cho ILogger<HomeController>
            var mockLogger = new Mock<ILogger<HomeController>>();

            // Khởi tạo HomeController với mock logger
            var controller = new HomeController(mockLogger.Object);

            // Gọi action Index
            var result = controller.Index();

            // Kiểm tra kết quả
            Assert.IsType<ViewResult>(result);
        }
    }
}
