using Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        IBll.ICategoryBll c;
        public CategoryController(IBll.ICategoryBll c)
        {
            this.c = c;
        }
        [HttpGet]
        public async Task<List<CategoryDto>> GetCategories()
        {
            return await this.c.GetCategories();
        }
    }
}
