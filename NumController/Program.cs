using Microsoft.AspNetCore.Mvc;

namespace Trabajo_3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NumController : ControllerBase
    {
        // GET: api/num/electionday
        [HttpGet("electionday")]
        public string GetElectionDay()
        {
            // Ejemplo: supongamos que la segunda vuelta es el 20 de octubre de 2025
            DateTime electionDay = new DateTime(2025, 10, 20);
            DateTime today = DateTime.Today;

            int daysRemaining = (electionDay - today).Days;

            return $"Faltan {daysRemaining} días para la segunda vuelta";
        }

        // POST: api/num/isPerfect
        [HttpPost("isPerfect")]
        public string IsPerfect([FromBody] int number)
        {
            if (number <= 0) return "El número debe ser mayor que 0";

            int sum = 0;
            for (int i = 1; i < number; i++)
            {
                if (number % i == 0)
                    sum += i;
            }

            if (sum == number)
                return $"{number} es un número perfecto";
            else
                return $"{number} no es un número perfecto";
        }
    }
}
