using Dal.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class OrderConverter
    {

        public static Dto.OrderDto ToOrdersDto(Order order)
        {
            int sum = 0;
            foreach (var Detail in order.OrderDetails)
            {
                sum += (int)Detail.Quantity * (int)Detail.Product.Price;

            }
            return new Dto.OrderDto()
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                CustomerName = order.Customer.FullName,
                customerEmail=order.Customer.Email,
                OrderDetails = OrderDetailConverter.ToListOrdersDetailsDto(order.OrderDetails.ToList()),
                TotalPayment = sum

            };
        }
        public static List<Dto.OrderDto> ToListOrdersDto(List<Order> orders)
        {
            List<Dto.OrderDto> l = new List<Dto.OrderDto>();
            foreach (var Order in orders)
            {
                l.Add(ToOrdersDto(Order));
            }
            return l;
        }
    }
}