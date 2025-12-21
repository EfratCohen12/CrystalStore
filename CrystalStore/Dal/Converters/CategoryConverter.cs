using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class CategoryConverter
    {
        public static Dto.CategoryDto ToCategoryDto(models.Category category)
        {
            return new Dto.CategoryDto()
            {
                CategoryName = category.CategoryName,
                Products = ProductConverter.ToListProductDto(category.Products.ToList())
            };
        }
        
    }
}
