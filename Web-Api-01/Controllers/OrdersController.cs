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
    public class OrdersController : ControllerBase
    {

        private ApiDbContext _db;

        public OrdersController(ApiDbContext dbContext)
        {
            this._db = dbContext;
        }

        [Authorize(Roles ="Admin")]
        [HttpGet("admin")]
        public async Task<IActionResult> GetAllOrders(
            int pageNumber = 1,
            int pageSize = 10,
            [FromQuery]string? status = null,
            [FromQuery]DateTime? startDate =null,
            [FromQuery]DateTime? endDate = null,
            [FromQuery]string? user =null
            )
        {
            var query = _db.Orders.AsQueryable();
            //filter
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status.ToLower() == status.ToLower());

            }
            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }
            if (endDate.HasValue) 
            { 
                query = query.Where(o => o.OrderDate <= endDate.Value);
            }
            if(!string.IsNullOrEmpty(user))
            {
                query = query.Where(o => o.User.Name.ToLower().Contains(user.ToLower()) || o.User.Email.Contains(user));
            }
            var orders = await query.OrderByDescending(o => o.OrderDate).Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(o => new
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    UserName = o.User.Name,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    Address = o.Address
                }).ToListAsync();
            return Ok(orders);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/{status}")]
        public async Task<IActionResult> GetPendingOrdersForAdmin(int pageNumber = 1,int pageSize = 10,string status ="pending")
        {
           var pedingOrders =  await _db.Orders.Where(o => o.Status == status)
                .OrderByDescending(o =>o.OrderDate)
                .Skip((pageNumber -1 )* pageSize).Take(pageSize)
                .Select(o => new
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    UserName = o.User.Name,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    Address = o.Address
                }).ToListAsync();
            return Ok(pedingOrders);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/{orderId:int}/admindetails")]
        public async Task<IActionResult> GetOrderDetailsForAdmin(int orderId)
        {
            var orderDetails = await _db.OrderDetails.Where(o => o.OrderId == orderId)
                 .Include(o => o.Product)
                 .Select(o => new
                 {
                     Id = o.OrderId,
                     Qty = o.Qty,
                     TotalAmount = o.TotalAmount,
                     ProductId = o.ProductId,
                     ProductName = o.Product.Name,
                     ProductImageUrl = o.Product.ImageUrl,
                     ProductPrice = o.Product.Price,
                 }).ToListAsync();
            return Ok(orderDetails);
        }

        //更新订单状态
        [Authorize(Roles = "Admin")]
        [HttpPut("{orderId:int}/status")]
        public async Task<IActionResult> UpdateOrdersStatus(int orderId, [FromQuery] string orderStatus) {
            if(orderStatus != "completed" && orderStatus != "cancelled")
            {
                return BadRequest("更新状态必须是completed/cancelled");
            }
            var order = await _db.Orders.FindAsync(orderId);
            if (order == null) {
                return NotFound("未找到订单号");
            }
            order.Status = orderStatus;
            await _db.SaveChangesAsync();
            return Ok(order);

        }




        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            //从auth查找用户
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }
            var orders = await _db.Orders
                .Where(o => o.UserId == user.Id)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .ToListAsync();
            return Ok(orders);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Order order)
        {
            await _db.Orders.AddAsync(order);
            await _db.SaveChangesAsync();

            var cartItems = await _db.ShoppingCartItems.Where(s => s.UserId == order.UserId).ToListAsync();

            //order
            order.OrderDate = DateTime.UtcNow;
            order.Status = "Pending";
            order.TotalAmount = cartItems.Sum(c => c.TotalAmount);

            foreach (var item in cartItems) {
                var orderDetail = new OrderDetails
                {
                    UnitPrice = item.UnitPrice,
                    TotalAmount = item.TotalAmount,
                    Qty = item.Qty,
                    ProductId = item.ProductId,
                    OrderId = order.Id,
                };
                await _db.OrderDetails.AddAsync(orderDetail);           
            }
            await _db.SaveChangesAsync();
            _db.ShoppingCartItems.RemoveRange(cartItems);
            await _db.SaveChangesAsync();
            return Ok(order);


        }

    }
}
