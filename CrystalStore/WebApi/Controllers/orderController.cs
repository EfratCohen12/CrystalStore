using Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class orderController : ControllerBase
    {
        IBll.IOrderBll o;
        public orderController(IBll.IOrderBll o)
        {
            this.o = o;
        }
        [HttpPut]
        public async Task<OrderDto> insertOrder(OrderDto order)
        {
            return await o.insertOrder(order);
        }
    }
}
