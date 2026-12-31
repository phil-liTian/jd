using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Service.Repository.Mongo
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
        /// 新增数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(OrderDetailExpand entity)
        {
            Insert(entity);
        }

        /// <summary>
        /// 设置分佣比例信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isBrokerageShare"></param>
        /// <param name="mbScale"></param>
        /// <param name="pbScale"></param>
        public void UpdateBrokerageScale(long id, bool isBrokerageShare, double mbScale, double pbScale)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsBrokerageShare, isBrokerageShare).Set(x => x.MBScale, mbScale).Set(x => x.PBScale, pbScale)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
