using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto
{
    public class OrderDto
    {
        public int OrderId { get; set; }

        public string CustomerName { get; set; }

        public string customerEmail { get; set; }

        public DateOnly OrderDate { get; set; }

        public decimal? TotalPayment { get; set; }

        public  List<OrderDetailDto> OrderDetails { get; set; } = new List<OrderDetailDto>();
    }

}
