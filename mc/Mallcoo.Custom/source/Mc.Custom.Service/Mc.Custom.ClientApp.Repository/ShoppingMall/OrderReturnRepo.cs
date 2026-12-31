using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.ShoppingMall;
using Mc.Custom.MySQL;

namespace Mc.Custom.ClientApp.Repository.ShoppingMall
{
    public class OrderReturnRepo : ShoppingMallBaseRepository_MySQL<OrderReturn, long>
    {
        public OrderReturnRepo() : base("order_return")
        {
        }
    }
}
