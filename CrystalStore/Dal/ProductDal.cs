using Dal.models;
using Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class ProductDal:IDal.IProductDal
    {
        CrystalStoreContext db;
        public ProductDal(CrystalStoreContext db)
        {
            this.db = db;
        }
        public async Task<List<ProductDto>> GetProducts()
        {
            var products = await db.Products
                .Include(d => d.Category)
                .Include(d => d.Company)
                .Include(d => d.OrderDetails)
                .ToListAsync();

            return Converters.ProductConverter.ToListProductDto(products);
        }

    }
}
