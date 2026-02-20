using CoffeeMachineAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace CoffeeMachineAPI.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void BrewCoffee_ReturnsOk_WhenNot5thRequest()
        {
            var controller = new CoffeeController();

            var result = controller.BrewCoffee();

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void BrewCoffee_Returns503_On5thRequest()
        {
            var controller = new CoffeeController();

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Call 5 times
            for (int i = 0; i < 4; i++) controller.BrewCoffee();

            var result = controller.BrewCoffee();

            // Assert the result type
            var emptyResult = Assert.IsType<EmptyResult>(result);

            // Assert the status code
            Assert.Equal(StatusCodes.Status503ServiceUnavailable, controller.Response.StatusCode);
        }

        [Fact]
        public void BrewCoffee_Returns418_OnApril1st()
        {
            var controller = new CoffeeController
            {
                ForceApril1 = true // Assuming this property forces the date to April 1st for testing purposes
            };

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = controller.BrewCoffee();

            // Assert the result type
            var emptyResult = Assert.IsType<EmptyResult>(result);

            // Assert the status code
            Assert.Equal(418, controller.Response.StatusCode);
        }
    }
}