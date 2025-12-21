using Dal.Converters;
using Dal.models;
using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class ShoppingCartItemConverter
    {
        public static ShoppingCartItemDto ToShoppingCartItemDto(ShoppingCartItem shoppingCartItem)
        {
            return new ShoppingCartItemDto()
            {
                CartId = shoppingCartItem.CartId,
                Quantity = shoppingCartItem.Quantity,
                Price = (shoppingCartItem.Quantity * shoppingCartItem.Product.Price),
                Product = new Dto.ProductOrderDto()
                {
                    ProductId = shoppingCartItem.ProductId,
                    ProductName = shoppingCartItem.Product.ProductName,
                    Price = shoppingCartItem.Price,
                    ImageUrl = shoppingCartItem.Product.ImageUrl
                }
            };
        }
        public static List<ShoppingCartItemDto> ToListShoppingCartItemsDto(List<ShoppingCartItem> shoppingCartItems)
        {
            List<ShoppingCartItemDto> l = new List<ShoppingCartItemDto>();
            foreach (var shoppingCartItem in shoppingCartItems)
            {
                l.Add(ToShoppingCartItemDto(shoppingCartItem));
            }
            return l;
        }
    }
}




