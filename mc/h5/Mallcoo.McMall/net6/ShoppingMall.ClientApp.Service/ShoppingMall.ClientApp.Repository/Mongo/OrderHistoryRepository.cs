using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class OrderHistoryRepository : ShoppingMallBaseRepository_Mongo<OrderHistory, string>
    {
        public OrderHistoryRepository()
        {

        }
    }
}
