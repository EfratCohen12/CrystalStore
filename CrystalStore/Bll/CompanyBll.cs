using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class CompanyBll:IBll.ICompanyBll
    {
        IDal.ICompanyDal c;
        public CompanyBll(IDal.ICompanyDal c)
        {
            this.c = c;
        }
        public async Task<List<CompanyDto>> GetCompanies()
        {
            return await c.GetCompanies();
        }

    }
}

