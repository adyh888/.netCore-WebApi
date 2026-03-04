using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_Api_01.Data;

namespace Web_Api_01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private ApiDbContext _db;

        public AdminController(ApiDbContext context)
        {
            this._db=context;
        }
    }
}
