using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private static List<Order> orders = new List<Order>
    {
        new Order { Id = 1, Item = "Laptop", CreationDate = DateTime.Now.AddDays(-2) },
        new Order { Id = 2, Item = "Mouse", CreationDate = DateTime.Now.AddDays(-1) }
    };

    // 1. GET /api/orders → lista mock
    [HttpGet]
    public ActionResult<IEnumerable<Order>> GetAll()
    {
        return Ok(orders);
    }

    // 2. POST /api/orders → crear orden
    [HttpPost]
    public ActionResult<Order> Create([FromBody] Order newOrder)
    {
        newOrder.Id = orders.Count + 1;
        newOrder.CreationDate = DateTime.Now;
        orders.Add(newOrder);
        return CreatedAtAction(nameof(GetById), new { id = newOrder.Id }, newOrder);
    }

    // 3. GET /api/orders/{id} → detalle
    [HttpGet("{id}")]
    public ActionResult<Order> GetById(int id)
    {
        var order = orders.FirstOrDefault(o => o.Id == id);
        if (order == null)
            return NotFound();

        return Ok(order);
    }
}