using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Api_01.Data;
using Web_Api_01.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Web_Api_01.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private ApiDbContext _context;

        public CategoriesController(ApiDbContext context)
        {
            this._context = context;
        }

        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Categories.ToListAsync());
        }


        // POST api/<CategoriesController>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Category category)
        {
            if(category == null)
            {
                return BadRequest("Category is null");
            }
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }

        // PUT api/<CategoriesController>/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Category category)
        {
           var findCategory =  await _context.Categories.FindAsync(id);
            if(findCategory == null)
            {
                return NotFound("Category not found");
            }
            findCategory.Name = category.Name;
            await _context.SaveChangesAsync();
            return Ok(findCategory);
        }

        // DELETE api/<CategoriesController>/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var findCategory = await _context.Categories.FindAsync(id);
            if (findCategory == null)
            {
                return NotFound("Category not found");
            }
            _context.Categories.Remove(findCategory);
            await _context.SaveChangesAsync();
            return Ok(findCategory);
        }
    }
}
