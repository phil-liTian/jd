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
    /// 京东进件工单仓储
    /// </summary>
    public interface IJdaShopApplyMentOrderRepository : IMongoRepository<JdaShopApplyMentOrder, long>
    {
        /// <summary>
        /// 根据商户支付账号Id获取进件订单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<JdaShopApplyMentOrder> GetOrderByShopAccountId(long accountId);

        /// <summary>
        /// 获取未完结状态的工单
        /// </summary>
        /// <returns></returns>
        Task<List<JdaShopApplyMentOrder>> GetUnFinishedOrderList();

        /// <summary>
        /// 更新进件工单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateApplyMentState(JdaShopApplyMentOrder order);
        /// <summary>
        /// 进件工单成功处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateSuccessState(JdaShopApplyMentOrder order);
        /// <summary>
        /// 获取所有进件工单
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<JdaShopApplyMentOrder>> GetAllApplyMentOrderList(ApplyChannelType channel);
        /// <summary>
        /// 获取完结的进件工单
        /// </summary>
        /// <returns></returns>
        Task<List<JdaShopApplyMentOrder>> GetFinishedOrderList();

        /// <summary>
        /// 查询聚合所有的进件工单
        /// </summary>
        /// <returns></returns>
        Task<List<JdaShopApplyMentOrder>> QueryJdaApplyMentOrderList();

        /// <summary>
        /// 同步工单Pos信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task SyncHeLiPosApplyOrder(JdaShopApplyMentOrder order);
        /// <summary>
        /// 同步工单白条信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task SyncWhiteBillApplyOrder(JdaShopApplyMentOrder order);
        /// <summary>
        /// 同步工单Qr信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task SyncHeLiQrApplyOrder(JdaShopApplyMentOrder order);
    }
}
