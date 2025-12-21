using Dal.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class ProductConverter
    {
        public static Dto.ProductDto ToProductDto(models.Product product)
        {
            return new Dto.ProductDto()
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryName = product.Category?.CategoryName?.Trim(),
                CompanyName = product.Company?.CompanyName?.Trim(),
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                LastUpdate = product.LastUpdate
            };
        }

        public static List<Dto.ProductDto> ToListProductDto(List<Product> products)
        {
            List<Dto.ProductDto> l = new List<Dto.ProductDto>();
            foreach (var product in products)
            {
                l.Add(ToProductDto(product));
            }
            return l;
        }
    }
}
