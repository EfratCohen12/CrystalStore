using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto
{
    public class CategoryDto
    {
        public string CategoryName { get; set; }
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();


    }
}
