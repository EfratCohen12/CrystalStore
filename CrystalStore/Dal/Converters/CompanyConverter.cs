using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class CompanyConverter
    {
        public static Dto.CompanyDto ToCompanyDto(models.Company company)
        {
            return new Dto.CompanyDto()
            {
                CompanyName = company.CompanyName,
                Products = ProductConverter.ToListProductDto(company.Products.ToList())
            };
        }
    }
}
