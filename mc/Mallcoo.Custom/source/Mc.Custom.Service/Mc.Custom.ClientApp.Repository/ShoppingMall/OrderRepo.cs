using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.ShoppingMall;
using Mc.Custom.MySQL;

namespace Mc.Custom.ClientApp.Repository.ShoppingMall
{
    public class OrderRepo : ShoppingMallBaseRepository_MySQL<Order, long>
    {
        public OrderRepo() : base("order")
        {
        }
    }
}
