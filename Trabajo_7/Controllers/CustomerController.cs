using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private static List<Customer> customers = new List<Customer>
    {
        new Customer { Id = 1, Name = "Ana López", Email = "ana@example.com" },
        new Customer { Id = 2, Name = "Carlos Pérez", Email = "carlos@example.com" }
    };

    // GET /api/customers → lista mock
    [HttpGet]
    public ActionResult<IEnumerable<Customer>> GetAll()
    {
        return Ok(customers);
    }

    // GET /api/customers/{id} → detalle
    [HttpGet("{id}")]
    public ActionResult<Customer> GetById(int id)
    {
        var customer = customers.FirstOrDefault(c => c.Id == id);
        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    // POST /api/customers → crear cliente
    [HttpPost]
    public ActionResult<Customer> Create([FromBody] Customer newCustomer)
    {
        newCustomer.Id = customers.Count + 1;
        customers.Add(newCustomer);
        return CreatedAtAction(nameof(GetById), new { id = newCustomer.Id }, newCustomer);
    }
}