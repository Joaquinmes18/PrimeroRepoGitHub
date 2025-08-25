using Microsoft.AspNetCore.Mvc;

namespace Trabajo_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NumController : ControllerBase
    {
        [HttpGet("electionday")]
        public string GetElectionDay()
        {
            
            DateTime electionDay = new DateTime(2025, 10, 20);
            DateTime today = DateTime.Today;

            int daysRemaining = (electionDay - today).Days;

            return $"{daysRemaining} days left for the second leg";
        }

        [HttpPost("isPerfect")]
        public string IsPerfect([FromBody] int number)
        {
            if (number <= 0) return "The number has to be bigger than 0";

            int sum = 0;
            for (int i = 1; i < number; i++)
            {
                if (number % i == 0)
                    sum += i;
            }

            if (sum == number)
                return $"{number} the number is perfect";
            else
                return $"{number} the number is imperfect";
        }
    }
}
