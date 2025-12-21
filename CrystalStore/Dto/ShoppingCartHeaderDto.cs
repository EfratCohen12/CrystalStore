using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto
{
    public class ShoppingCartHeaderDto
    {
        public int CartId { get; set; }

        public DateTime StartDate { get; set; }

        public CustomerDto  Customer { get; set; } = null!;

        public List <ShoppingCartItemDto> ShoppingCartItems { get; set; } = new List<ShoppingCartItemDto>();
    }
}
