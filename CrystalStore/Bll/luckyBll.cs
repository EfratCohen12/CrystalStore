using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll
{
    public class luckyBll: IBll.IluckyBll
    {
        IDal.IluckyDal l;
        public luckyBll(IDal.IluckyDal l)
        {
            this.l = l;
        }
        public async Task<decimal> getPercent(string color)
        {
            decimal percent = await l.getPercent(color);
            return percent;
        }
    }
}
