using Microsoft.AspNetCore.Mvc;

namespace Trabajo_3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController
    {
        [HttpGet]
        public string Get() => "Hello, world";
        [HttpPost]
        public string PostHello([FromBody] string name)
        {
            return $"Hello {name}";
        }
        [HttpPost("json")]
        public string PostHelloFromJson([FromBody] JsonHelper json)
        {
            return $"hello {json.name}";
        }

        [HttpGet("dogs")]
        public string[] GetDogs()
        {
            string[] razasDePerro = new string[] { "Labrador", "Bulldog", "Beagle" };
            return razasDePerro;
        }

        [HttpPost("eliminate")]
        public string PostName([FromBody] string name)
        {
            return name.Substring(1, name.Length - 2);
        }
        [HttpPost("calculate")]
        public double CalculateOperation([FromBody] CalculationRequest request)
        {
            double result = 0;

            switch (request.Operator)
            {
                case "+":
                    result = request.Number1 + request.Number2;
                    break;
                case "-":
                    result = request.Number1 - request.Number2;
                    break;
                case "*":
                    result = request.Number1 * request.Number2;
                    break;
                case "/":
                    result = request.Number1 / request.Number2;
                    break;
            }

            return result;
        }
    }

}
