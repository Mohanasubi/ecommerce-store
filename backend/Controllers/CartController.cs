using ECommerce.Models;
using ECommerce.Services;
using ECommerce.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace ECommerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;
        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("addToCart")]
        public async Task<IActionResult> AddToCart([FromBody] CartRequest cartRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Returns 400 with validation errors
            }

            try
            {
                var response = await _cartService.AddToCartAsync(cartRequest);
                Console.WriteLine(response);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                // Invalid user/product input
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Unexpected errors
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpPut("editCart")]
        public async Task<IActionResult> EditCart([FromBody] CartRequest cartRequest)
        {

            try
            {
                var response = await _cartService.EditCartAsync(cartRequest);
                Console.WriteLine(response);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{userId}/{productId}")]
        public async Task<IActionResult> DeleteCartItem(string productId,  string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(productId) || string.IsNullOrEmpty(userId))
                {
                    return BadRequest("Product ID and User ID are required.");
                }

                await _cartService.DeleteCartItemAsync(productId, userId);
                return Ok(new { message = "Cart item deleted successfully." });
            }
            catch (InvalidOperationException ex)
            {
                // Handle the case where the item wasn't found
                return NotFound(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }


        [HttpGet("getCart/{userId}")]
        public async Task<IActionResult> GetCartByUserId(string userId)
        {
            try
            {
                // 1. Validate the user ID
                if (string.IsNullOrEmpty(userId))
                {
                    return BadRequest("User ID is required.");
                }

                // 2. Call the service to get the cart items
                var cartItems = await _cartService.GetCartByUserIdAsync(userId);

                // 3. Return the results
                if (cartItems == null || cartItems.Count == 0)
                {
                    // You can return a 404 or an empty list depending on your API design
                    return NotFound("No cart items found for this user.");
                }

                return Ok(cartItems);
            }
            catch (System.Exception)
            {
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
        }
}
