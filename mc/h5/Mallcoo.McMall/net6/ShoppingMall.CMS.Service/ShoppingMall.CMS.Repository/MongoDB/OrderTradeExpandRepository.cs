using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 交易单拓展表
    /// </summary>
    public class OrderTradeExpandRepository : ShoppingMallBaseRepository_Mongo<OrderTradeExpand, long>
    {
        /// <summary>
        /// 获取订单交易对应的扩展信息
        /// </summary>
        /// <param name="orderTradeIDs"></param>
        /// <returns></returns>
        public List<OrderTradeExpand> GetListByTradeIDs(IEnumerable<long> orderTradeIDs)
        {
            var filter = Filter.Where(x => orderTradeIDs.Contains(x.OrderTradeID));

            return GetList(filter);
        }
    }
}
