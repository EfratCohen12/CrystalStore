using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class CategoryBll:IBll.ICategoryBll
    {
        IDal.ICategoryDal c;
        public CategoryBll(IDal.ICategoryDal c) 
        { 
            this.c = c;
        }
        public async Task<List<CategoryDto>> GetCategories()
        {
            return await c.GetCategories();
        }

    }
}
