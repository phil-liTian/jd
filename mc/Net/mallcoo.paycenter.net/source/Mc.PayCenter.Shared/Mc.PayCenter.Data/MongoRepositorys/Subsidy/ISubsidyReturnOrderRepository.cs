using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 补差回退订单操作
    /// </summary>
    public interface ISubsidyReturnOrderRepository : IMongoRepository<SubsidyReturnOrder, String>
    {
        /// <summary>
        /// 更新补差回退订单
        /// </summary>
        /// <param name="subsidyReturnOrder"></param>
        /// <returns></returns>
        Task UpdateReturnData(SubsidyReturnOrder subsidyReturnOrder);

        /// <summary>
        /// 获取补差回退订单列表
        /// </summary>
        /// <param name="lists"></param>
        /// <returns></returns>
        Task<List<SubsidyReturnOrder>> GetSubsidyReturnOrderList(List<string> lists);

        /// <summary>
        /// 获取完成补差回退的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<SubsidyReturnOrder>> GetCompleteSubsidyReturnOrders(long mallId, string beginTime, string endTime, long accountId);

        /// <summary>
        /// 获取完成补差回退的渠道订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<SubsidyReturnOrder>> GetCompleteChannelSubsidyReturnOrders(long mallId, string beginTime, string endTime, long accountId, int channel);
    }
}
