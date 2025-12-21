using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IDal
{
    public interface IcustomerDal
    {
        public Task<List<CustomerDto>> GetCustomers();
        public Task<CustomerDto> insertCustomer(CustomerDto customer);
        
    }
}
