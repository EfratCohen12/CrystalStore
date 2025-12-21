using Dal.models;
using Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public  class ProductController : ControllerBase
    {
        IBll.IProductBll p;
        public ProductController(IBll.IProductBll p)
        {
            this.p = p;
        }

        [HttpGet]
        public async Task <List<ProductDto>> GetProducts()
        {return await p.GetProducts(); }


        [HttpGet("GetProductById")]
        public async Task<ProductDto> GetProductById(int productId)
        {
            return await p.GetProductById(productId);
        }

        [HttpGet("SortByCategory")]
        public async Task<List<ProductDto>> getProductsByCategory(string Category)
        {
            return await p.getProductsByCategory(Category);
        }

        [HttpGet("SortByFilterPrice")]
        public async Task<List<ProductDto>> getProductsByFilterPrice(int FilterPrice)
        {
            return await p.getProductsByFilterPrice(FilterPrice);
        }
    }
}
