using Dal.Converters;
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
    public class CompanyDal : IDal.ICompanyDal
    {
        CrystalStoreContext db;
        public CompanyDal(CrystalStoreContext db)
        {
            this.db = db;
        }
        public async Task<List<CompanyDto>> GetCompanies()
        {
            return await db.Companies
                .Include(d => d.Products)
                .Select(c => CompanyConverter.ToCompanyDto(c))
                .ToListAsync();
        }
    }
}

