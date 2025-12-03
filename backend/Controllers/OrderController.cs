using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost("createOrderSummary")]
        public async Task<IActionResult> CreateOrderSummary([FromBody] List<ProductOrderRequest> cartItems)
        {
            try
            {
                var response = await _orderService.CreateOrderSummaryAsync(cartItems);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        // In OrderController.cs
        [HttpPost("updateQuantity")]
        public async Task<IActionResult> UpdateQuantity([FromBody] ProductOrderRequest request)
        {
            if (request == null || request.Quantity <= 0)
            {
                return BadRequest("Invalid product quantity.");
            }

            try
            {
                var updatedSummary = await _orderService.UpdateQuantityAsync(request.ProductId, request.Quantity);
                return Ok(updatedSummary);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (System.Exception)
            {
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }


       
        [HttpPost("single-order-summary")]
        public async Task<IActionResult> GetSingleOrderSummary([FromBody] ProductOrderRequest request)
        {
            try
            {
                var summary = await _orderService.CreateSingleOrderSummaryAsync(request);
                return Ok(summary);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (System.Exception)
            {
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
