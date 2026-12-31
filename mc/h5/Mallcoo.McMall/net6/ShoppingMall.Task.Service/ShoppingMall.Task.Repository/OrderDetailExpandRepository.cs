using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单明细拓展表 仓储
    /// </summary>
    public class OrderDetailExpandRepository : ShoppingMallBaseRepository_Mongo<OrderDetailExpand, long>
    {
        /// <summary>
        /// 获取指定订单下所有的订单明细扩展记录
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public List<OrderDetailExpand> GetListByODIds(IEnumerable<long> orderDetailIDs)
        {
            var filter = Filter.Where(x => orderDetailIDs.Contains(x.OrderDetailID));
            return GetList(filter);
        }

        /// <summary>
        /// 设置抽佣信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mbAmount"></param>
        /// <param name="pbAmount"></param>
        public void UpdateBrokerageAmount(long id, double mbAmount, double pbAmount)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.MBAmount, mbAmount).Set(x => x.PBAmount, pbAmount)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
