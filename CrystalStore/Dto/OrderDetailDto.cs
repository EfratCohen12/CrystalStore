using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto
{
    public class OrderDetailDto
    {

        public int Quantity { get; set; }

        public ProductOrderDto Product { get; set; } = null!;
    }
}
