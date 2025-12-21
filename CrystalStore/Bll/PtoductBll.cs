using Dto;

namespace Bll
{
    public class PtoductBll : IBll.IProductBll
    {
        IDal.IProductDal p;
        public PtoductBll(IDal.IProductDal p)
        { this.p = p; }

        public async Task<List<ProductDto>> GetProducts()
        {
            return await this.p.GetProducts();
        }

        public async Task<ProductDto> GetProductById(int productId)
        {
            var products = await this.p.GetProducts();
            return products.FirstOrDefault(p => p.ProductId == productId);
        }

        public async Task<List<ProductDto>> getProductsByCategory(string Category)
        {
            var products = await this.p.GetProducts();
            return products
                .Where(p => p.CategoryName.Contains(Category))
                .ToList();
        }

        public async Task<List<ProductDto>> getProductsByFilterPrice(int FilterPrice)
        {
            var products = await this.p.GetProducts();
            return products
                .Where(p => p.Price <= FilterPrice)
                .ToList();
        }
    }
}