using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class CustomerConverter
    {
        public static Dto.CustomerDto ToCustomerDto (models.Customer customer)
        {
            return new Dto.CustomerDto()
            {
                Address = customer.Address,
                Phone = customer.Phone,
                FullName = customer.FullName,
                Email = customer.Email,
                BirthDate = customer.BirthDate,
                Orders = OrderConverter.ToListOrdersDto(customer.Orders.ToList())

            }; 
        }
    }
}
