using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ShoppingMall.Task.Repository
{
    public class OrderProductSnapshootRepository: ShoppingMallBaseRepository_Mongo<OrderProductSnapshoot, long>
    {

        public List<T> GetByOrderTradeNo<T>(string orderTradeNo) {
            var info = Get(o => o.OrderTradeNo == orderTradeNo);
            if (info == null ||string.IsNullOrEmpty(info.ProductJsonStr)) {
                return new List<T>();
            }

            return JsonConvert.DeserializeObject<List<T>>(info.ProductJsonStr);

        }

    }
}
