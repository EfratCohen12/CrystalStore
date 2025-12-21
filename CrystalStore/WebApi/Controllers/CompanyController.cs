using Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        IBll.ICompanyBll c;
        public CompanyController(IBll.ICompanyBll c)
        {
            this.c = c;
        }
        [HttpGet]
        public async Task<List<CompanyDto>> GetCompanies()
        {
            return await this.c.GetCompanies();
        }

    }
}
