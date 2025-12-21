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
    public class CustomerDal:IDal.IcustomerDal
    {
        CrystalStoreContext db;
        public CustomerDal(CrystalStoreContext db)
        {
            this.db = db;
        }

        public async Task<List<CustomerDto>> GetCustomers()
        {
            return await db.Customers
                .Select(p => new CustomerDto
                {
                    FullName = p.FullName,
                    Email = p.Email
                })
                .ToListAsync();
        }
    
        public async Task<CustomerDto> insertCustomer(CustomerDto customer)
        {
            var newCustomer = new Customer
            {
                FullName = customer.FullName,
                Email = customer.Email,
                Address = customer.Address,
                BirthDate = customer.BirthDate,
                Phone = customer.Phone
            };

            await db.Customers.AddAsync(newCustomer);
            await db.SaveChangesAsync();

            return null;
        }

    }
}
