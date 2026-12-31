using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository
{
    public interface ITuanBuyChanceOrderRepository
    {
        /// <summary>
        /// 验重
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<bool> ExistOrderAsync(string orderId);
        /// <summary>
        /// 插入记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task Insert(TuanBuyChanceOrder order);

        /// <summary>
        /// 同步验重
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        bool ExistOrdersync(string orderId);
        /// <summary>
        /// 同步插入数据
        /// </summary>
        /// <param name="record"></param>
        void InsertOrdersync(TuanBuyChanceOrder record);

        /// <summary>
        /// 同步获取购买机会订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="activityId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<TuanBuyChanceOrder> GetOrderListSync(long mallId, long activityId, long userId);

        /// <summary>
        /// 同步更新机会订单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        bool UpdateBuyChanceOrderCountSync(TuanBuyChanceOrder order, int count);
    }
}
