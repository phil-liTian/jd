using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 拼团订单表
    /// </summary>
    public class GroupOrderRepository : ShoppingMallBaseRepository_Mongo<GroupOrder, long>
    {
        /// <summary>
        /// 更新拼团订单剩余可参与人数，通过利用FindOneAndUpdate原子性操作，可以实现库存锁定的效果
        /// </summary>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public GroupOrder OperatingRemainCount(long id,long count, long size)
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

        /// <summary>
        /// 更新拼团订单剩余可参与人数，通过利用FindOneAndUpdate原子性操作，可以实现库存锁定的效果
        /// </summary>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public GroupOrder OperatingRemainCount(string gOrderNo, long count)
        {
            var filter = Filter.And(
                     Filter.Eq(nameof(GroupOrder.GroupOrderNo), gOrderNo),
                     Filter.Eq(nameof(GroupOrder.GroupOrderStatus), GroupOrderStatus.OnGrouping));
            if (count < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(GroupOrder.RemainCount), Math.Abs(count)));
            }
            if (count > 0)
            {
                filter = Filter.And(filter,
                    Filter.Lte(nameof(GroupOrder.RemainCount), nameof(GroupOrder.Size)));
            }
            var update = Update.Inc(nameof(GroupOrder.RemainCount), count);
            return this.FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 获取拼团订单列表
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="gLadderIds"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public Tuple<long, List<GroupOrder>> GetList(long pid, List<long> gLadderIds, int pi = 1, int ps = 10)
        {
            //return base.GetList(x => x.RefID == productID && x.Status == Status.Normal, o => o.OrderBy(x => x.ID), pi, ps);
            var filterList = new List<FilterDefinition<GroupOrder>>();
            filterList.Add(Filter.Where(t => t.ProductID == pid && t.RemainCount > 0
                &&  t.GroupOrderStatus == GroupOrderStatus.OnGrouping));
            filterList.Add(Filter.Where(t => gLadderIds.Contains(t.GLadderID)));
            var filter = Filter.And(filterList); 
            SortDefinition<GroupOrder> sort = Sort.Descending(o=>o.UpdateTime).Ascending(o=>o.RemainCount).Ascending(o => o.EndTime);

            var count = base.Count(filter);

            List<GroupOrder> list = new List<GroupOrder>();
            if (pi < 0)
            {
                list = base.GetList(filter, null, sort: sort);
            }
            else
            {
                list = base.GetList(filter, null, sort: sort, limit: ps, skip: (pi - 1) * ps);
            }
           
            return new Tuple<long, List<GroupOrder>>(count, list);
        }

    }
}
