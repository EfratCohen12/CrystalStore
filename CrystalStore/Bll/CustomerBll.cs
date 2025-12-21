using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class CustomerBll: IBll.ICustomerBll
    {
        IDal.IcustomerDal c;
        public CustomerBll(IDal.IcustomerDal c)
        {
            this.c = c;
        }
        public async Task<CustomerDto> InsertCustomer(CustomerDto customer)
        {
            var customers = await c.GetCustomers();
            var isFound = customers
                .FirstOrDefault(c => c.FullName == customer.FullName && c.Email == customer.Email);

            if (isFound == null)
                return await c.insertCustomer(customer);
            else
                return null;
        }
    }
}
