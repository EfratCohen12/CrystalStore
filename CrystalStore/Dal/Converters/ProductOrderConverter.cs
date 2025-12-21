using Dal.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class ProductOrderConverter
    {
        public static Dto.ProductOrderDto ToProductOrderDto(Product product)
        {
            return new Dto.ProductOrderDto()
            {
                ProductId = product.ProductId,
                Price = product.Price,
                ProductName = product.ProductName,
                ImageUrl = product.ImageUrl
            };
        }
    }
}
