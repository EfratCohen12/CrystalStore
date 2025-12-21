using Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  
        public class luckyController : ControllerBase
        {
            IBll.IluckyBll l;
            public luckyController(IBll.IluckyBll l)
            {
                this.l = l;
            }
            [HttpGet]
            public async Task<decimal> getPercent(string color)
        {
            decimal percent = await l.getPercent(color); 
            return percent;
        }
    }
    }
