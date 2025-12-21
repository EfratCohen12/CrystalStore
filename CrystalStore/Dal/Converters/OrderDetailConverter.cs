using Dal.models;
using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Converters
{
    public class OrderDetailConverter
    {
        public static OrderDetailDto ToOrdersDetailsDto(OrderDetail orderDetail)
        {
            return new OrderDetailDto()
            {
                Quantity = orderDetail.Quantity,
                Product =ProductOrderConverter.ToProductOrderDto(orderDetail.Product)
            };
        }
        public static List<OrderDetailDto> ToListOrdersDetailsDto(List<OrderDetail> orderDetails)
        {
            List<OrderDetailDto> l = new List<OrderDetailDto>();
            foreach (var OrderDetail in orderDetails)
            {
                l.Add(ToOrdersDetailsDto(OrderDetail));
            }
            return l;
        }


    }
}
