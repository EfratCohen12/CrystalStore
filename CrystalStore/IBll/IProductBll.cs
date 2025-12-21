using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll
{
    public interface IProductBll
    {
        public Task<List<ProductDto>> GetProducts();
        public Task<List<ProductDto>> getProductsByCategory(string Category);
        public Task <List<ProductDto>> getProductsByFilterPrice(int FilterPrice);
        public Task <ProductDto> GetProductById(int productId);
    }
}
