using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class GroupOrderRepository : ShoppingMallBaseRepository_Mongo<GroupOrder, long>
    {

        /// <summary>
        /// 更新拼团订单剩余可参与人数，通过利用FindOneAndUpdate原子性操作，可以实现库存锁定的效果
        /// </summary>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public GroupOrder OperatingRemainCount(long id, long count, long size)
        {
            var filter = Filter.And(
                     Filter.Eq(nameof(GroupOrder.ID), id),
                     Filter.Eq(nameof(GroupOrder.GroupOrderStatus), GroupOrderStatus.OnGrouping));
            if (count < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(GroupOrder.RemainCount), Math.Abs(count)));
            }
            if (count > 0)
            {
                filter = Filter.And(filter,
                    Filter.Lte(nameof(GroupOrder.RemainCount), size - count));
            }
            var update = Update.Inc(nameof(GroupOrder.RemainCount), count);
            return this.FindOneAndUpdate(filter, update);
        }
    }
}
