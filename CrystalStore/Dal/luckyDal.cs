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
    public class luckyDal:IDal.IluckyDal
    {
        CrystalStoreContext db;
        public luckyDal(CrystalStoreContext db)
        {
            this.db = db;
        }

        public async Task<decimal> getPercent(string color)
        {
            var colorEntry = await db.ColorsDiscounts
                           .FirstOrDefaultAsync(c => c.Color == color);

            return colorEntry?.DiscountPercent ?? 0m;
        }
    }
}
