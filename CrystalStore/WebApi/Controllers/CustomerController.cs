using Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        IBll.ICustomerBll C;
        public CustomerController(IBll.ICustomerBll C)
        {
            this.C = C;
        }
        [HttpPut]
        public async Task<CustomerDto> InsertCustomer(CustomerDto customer)
        {
            return await C.InsertCustomer(customer);
        }
    }
}
