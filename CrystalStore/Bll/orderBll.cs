
using Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bll
{
    public class orderBll: IBll.IOrderBll

    {
        IDal.IOrderDal o;
        IDal.IcustomerDal oCustomer;
        public orderBll(IDal.IOrderDal o)
        {
            this.o = o;
          
        }
        public async Task<OrderDto > insertOrder(OrderDto order)
        {
            //var customers = await oCustomer.GetCustomers();
            //var customer = customers.FirstOrDefault(c => c.FullName == order.CustomerName && c.Email == order.customerEmail);
            //List<OrderDetail>l= new List<OrderDetail>();
            //for (int i = 0; i < order.OrderDetails.Count; i++)
            //{
            //   orderDetail = new OrderDetail(){
            //        Quantity = order.OrderDetails[i].Quantity,
            //        Product=new Product()
            //        {
            //            ProductName=
            //        }
            //   }
            //}
            //var newOrder = new Order
            //{
            //    Customer = new Customer()
            //    {Address=customer.Address,
            //    Phone=customer.Phone,
            //    FullName=customer.FullName,
            //    Email=customer.Email,
            //    BirthDate=customer.BirthDate,
            //    },
            //    OrderDate = DateOnly.FromDateTime(DateTime.Now),
            //    OrderDetails = ,
            //    TotalPayment = order.TotalPayment

            //};

            return null;
        }
    }
}

