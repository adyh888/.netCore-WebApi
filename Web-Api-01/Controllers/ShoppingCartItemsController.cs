using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Api_01.Data;
using Web_Api_01.Models;

namespace Web_Api_01.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingCartItemsController : ControllerBase
    {
        private ApiDbContext _db;

        public ShoppingCartItemsController(ApiDbContext apiDbContext)
        {
            this._db = apiDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }

           var cartItems =  await _db.ShoppingCartItems
                .Where(s => s.UserId == user.Id)
                .Include(s => s.Product)
                .Select(s => new
                {
                    s.Id,
                    s.Qty,
                    s.UnitPrice,
                    s.TotalAmount,
                    ProductName = s.Product.Name,
                    ProductDescription = s.Product.Description,
                    ProductImageUrl = s.Product.ImageUrl
                })
                .ToListAsync();

            return Ok(cartItems);
        }



        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] ShoppingCartItem shoppingCartItem )
        {
           var existingCartItem =   await _db.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductId == shoppingCartItem.ProductId && s.UserId == shoppingCartItem.UserId);

            if (existingCartItem != null) 
            { 
                existingCartItem.Qty += shoppingCartItem.Qty;
                existingCartItem.TotalAmount = existingCartItem.Qty * existingCartItem.UnitPrice;
            }
            else
            {
                var productRecord = await _db.Products.FindAsync(shoppingCartItem.ProductId);

                var newCartItem =new ShoppingCartItem
                {
                    ProductId = shoppingCartItem.ProductId,
                    UserId = shoppingCartItem.UserId,
                    Qty = shoppingCartItem.Qty,
                    UnitPrice = productRecord.Price,
                    TotalAmount = shoppingCartItem.Qty * productRecord.Price
                };
                await _db.ShoppingCartItems.AddAsync(newCartItem);

            }
            await _db.SaveChangesAsync();
            return Ok(shoppingCartItem);

        }


        [HttpPut]
        public async Task<IActionResult> Put([FromQuery] int productId, [FromQuery] string action)
        {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = await _db.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductId == productId && s.UserId == user.Id);
            if (cartItem == null)
            {
                return NotFound("Product not found in the cart");
            }
            switch (action.ToLower())
            {
                case "increase":
                    cartItem.Qty += 1;
                    break;
                case "decrease":
                    if(cartItem.Qty > 1)
                    {
                        cartItem.Qty -= 1;
                    }
                    else
                    {
                        _db.ShoppingCartItems.Remove(cartItem);
                    }
                    break;
                default:
                    return BadRequest("Invalid action Use increase or decrease");

            }

            cartItem.TotalAmount = cartItem.Qty * cartItem.UnitPrice;
            await _db.SaveChangesAsync();
            return Ok(cartItem);


        }


        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> Delete(int productId) {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = await _db.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductId == productId && s.UserId == user.Id);
            if (cartItem == null)
            {
                return NotFound("Product not found in the cart");
            }
             _db.ShoppingCartItems.Remove(cartItem);
            await _db.SaveChangesAsync();
            return Ok(cartItem);

        }

        }
}
