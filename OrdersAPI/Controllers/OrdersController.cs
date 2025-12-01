using Microsoft.AspNetCore.Mvc;
using OrdersAPI.DTOs;
using OrdersAPI.Services;

namespace OrdersAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] OrderCreateDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (order, missing) = await _orderService.CreateAsync(dto, ct);

            if (missing.Any())
                return BadRequest(new { error = "One or more productIds do not exist.", missing });

            if (order == null)
                return BadRequest(new { error = "Unable to create order." });

            // Need to fetch the created order as DTO
            var orderDto = await _orderService.GetByIdAsync(order.Id, ct);
            
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, orderDto);
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAll(CancellationToken ct)
        {
            var orders = await _orderService.GetAllAsync(ct);
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken ct)
        {
            var order = await _orderService.GetByIdAsync(id, ct);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}