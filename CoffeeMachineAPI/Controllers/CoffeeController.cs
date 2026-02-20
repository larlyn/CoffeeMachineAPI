using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachineAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CoffeeController : ControllerBase
    {
        private static int requestCount = 0;

        // Property you can set in tests
        public bool ForceApril1 { get; set; } = false;

        public CoffeeController()
        {}

        [HttpGet("brew-coffee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status418ImATeapot)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public IActionResult BrewCoffee()
        {
            int currentCount = Interlocked.Increment(ref requestCount);

            // "Singapore Standard Time" covers Manila, Philippines
            TimeZoneInfo manilaZone = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
            TimeSpan manilaOffset = manilaZone.BaseUtcOffset;

            DateTimeOffset dto = DateTimeOffset.UtcNow.ToOffset(manilaOffset); // Manila UTC+8

            // April 1st rule
            if (ForceApril1 || (dto.Month == 4 && dto.Day == 1))
            {
                Response.StatusCode = 418; // I'm a teapot
                return new EmptyResult();
            }

            // Every 5th call rule
            if (currentCount % 5 == 0)
            {
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable; // Service Unavailable
                return new EmptyResult();
            }

            return Ok(new
            {
                message = "Your piping hot coffee is ready",
                prepared = dto.ToString("yyyy-MM-ddTHH:mm:sszzz") // ISO 8601 format with timezone offset
            });
        }
    }
}
