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
    public class CategoryDal : IDal.ICategoryDal
    {
        CrystalStoreContext db;
        public CategoryDal(CrystalStoreContext db)
        {
            this.db = db;
        }
        public async Task<List<CategoryDto>> GetCategories()
        {
            return await db.Categories
                .Include(d => d.Products)
                .Select(c => CategoryConverter.ToCategoryDto(c))
                .ToListAsync();
        }
    }
}
