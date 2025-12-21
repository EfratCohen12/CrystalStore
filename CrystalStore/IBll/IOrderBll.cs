using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll
{
    public interface IOrderBll
    {
        public  Task<OrderDto> insertOrder(OrderDto order);
    }
}
