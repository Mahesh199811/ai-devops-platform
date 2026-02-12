using Microsoft.AspNetCore.Mvc;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private static readonly List<Order> Orders = new();

    [HttpGet]
    public IActionResult Get() => Ok(Orders);

    [HttpPost]
    public IActionResult Create(Order order)
    {
        Orders.Add(order);
        return Created("", order);
    }
}