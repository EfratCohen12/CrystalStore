using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class ShoppingCartHeaderConverter
    {
        public static Dto.ShoppingCartHeaderDto shoppingCartHeaderDto(models.ShoppingCartHeader ShoppingCartHeader)
        {
            return new Dto.ShoppingCartHeaderDto()
            {
                CartId = ShoppingCartHeader.CartId,
                StartDate = ShoppingCartHeader.StartDate,
                Customer = new Dto.CustomerDto()
                {
                    Address = ShoppingCartHeader.Customer.Address,
                    BirthDate = ShoppingCartHeader.Customer.BirthDate,
                    Email = ShoppingCartHeader.Customer.Email,
                    Phone = ShoppingCartHeader.Customer.Phone,
                    FullName = ShoppingCartHeader.Customer.FullName




                },
               
            ShoppingCartItems=ShoppingCartItemConverter.ToListShoppingCartItemsDto(ShoppingCartHeader.ShoppingCartItems.ToList()),


    };
        }

    }
}
