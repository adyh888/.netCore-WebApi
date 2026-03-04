using System.Threading.Tasks;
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
    public class ProductsController : ControllerBase
    {
        private ApiDbContext _db;

        public ProductsController(ApiDbContext db) 
        { 
            this._db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? Search, [FromQuery] int? categoryId, [FromQuery] string material, [FromQuery] string gender, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] int PageNumber=1, [FromQuery] int PageSize = 10 )
        {
            
            var query =  _db.Products.AsQueryable();
            if(!string.IsNullOrEmpty(Search))
            {
                query = query.Where(x => x.Name.ToLower().Contains(Search.ToLower())|| x.Description.ToLower().Contains(Search.ToLower()));
            }

            if (!string.IsNullOrEmpty(material))
            {
                query = query.Where(x => x.Material.ToLower() == material.ToLower());
            }
            if (!string.IsNullOrEmpty(gender))
            {
                query = query.Where(x => x.Gender.ToLower() == gender.ToLower());
            }
            if (minPrice.HasValue)
            {
                query =query.Where(x => x.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue) { 
                query = query.Where(x => x.Price <= maxPrice.Value);
            }
            if (categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }
            //带分页的查询
            var products =  await query.Skip((PageNumber - 1) * PageSize).Take(PageSize).ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var products = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (products == null)
            {
                return NotFound();
            }
            return Ok(products);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromForm]Product product)
        {
            var guid = Guid.NewGuid();
            var filePath =  Path.Combine("wwwroot", guid + ".jpg");
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await product.Image.CopyToAsync(stream);
            }
            product.ImageUrl = guid+ ".jpg";

            if (product == null)
            {
                return BadRequest("Product is null");
            }
            await  _db.Products.AddAsync(product);
            await  _db.SaveChangesAsync();
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromForm] Product product)
        {
            var productsFilter =await  _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (productsFilter != null) { 
                productsFilter.Price = product.Price;
                productsFilter.Description = product.Description;
                productsFilter.Name = product.Name;
                productsFilter.CategoryId = product.CategoryId;
                if(product.Image != null)
                {
                    //删除原有的图片
                    if (!string.IsNullOrEmpty(productsFilter.ImageUrl))
                    {
                        var oldFilePath = Path.Combine("wwwroot", productsFilter.ImageUrl);
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }
                    //保存新的图片
                    var guid = Guid.NewGuid();
                    var filePath = Path.Combine("wwwroot", guid + ".jpg");
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.Image.CopyToAsync(stream);
                    }
                    productsFilter.ImageUrl = guid + ".jpg";
                }
                await _db.SaveChangesAsync();
                return Ok(productsFilter);

            }
            else {                 
                return NotFound(); 
            }
            
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var productsFilter =await  _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (productsFilter != null)
            {
                //删除原有的图片
                if (!string.IsNullOrEmpty(productsFilter.ImageUrl))
                {
                    var oldFilePath = Path.Combine("wwwroot", productsFilter.ImageUrl);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }
                _db.Products.Remove(productsFilter);
               await  _db.SaveChangesAsync();
                return Ok(productsFilter);

            }
            else {                 
                return NotFound(); 
            }
            
        }

    }
}
