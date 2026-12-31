using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IShopApplyMentOrderRepository: IMongoRepository<ShopApplyMentOrder, long>
    {
        //Task<ShopApplyMentOrder> GetOrderByApplyMentOrderId(string applyOrderId);

        Task UpdateApplyMentState(ShopApplyMentOrder order);

        Task UpdateSuccessState(ShopApplyMentOrder order);


        /// <summary>
        /// 获取未完结状态的进件工单
        /// </summary>
        /// <returns></returns>
        Task<List<ShopApplyMentOrder>> GetUnFinishedOrderList();
        /// <summary>
        /// 获取渠道下所有的进件工单
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<ShopApplyMentOrder>> GetAllMentOrderList(ApplyMentChannel channel);

        /// <summary>
        /// 根据商户支付账号Id获取进件订单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<ShopApplyMentOrder> GetOrderByShopAccountId(long accountId);

        /// <summary>
        /// 获取修改结算信息的进件工单
        /// </summary>
        /// <param name="applyEndTime"></param>
        /// <returns></returns>
        Task<List<ShopApplyMentOrder>> GetFinishedOrderSettlementList(string applyEndTime);
        /// <summary>
        /// 设置进件工单已同步
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateOperateSyncState(ShopApplyMentOrder order);

        /// <summary>
        /// 修改进件工单结算信息状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateSettleMentStatus(ShopApplyMentOrder order);

        /// <summary>
        /// 重置进件刷数据
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateApplyMentOrderData(ShopApplyMentOrder order);

        /// <summary>
        /// 获取所有进件工单
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<ShopApplyMentOrder>> GetAllList(ApplyMentChannel channel);
        /// <summary>
        /// 获取进件成功工单列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        Task<List<ShopApplyMentOrder>> GetAllFinishOrders();
        /// <summary>
        /// 查询微信进件工单列表
        /// </summary>
        /// <returns></returns>
        Task<List<ShopApplyMentOrder>> QueryWxApplyOrderList();
        /// <summary>
        /// 分页获取进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="platAccountId"></param>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
        /// <param name="shopId"></param>
        /// <param name="mchId"></param>
        /// <param name="accountType"></param>
        /// <param name="wxMerchantState"></param>
        /// <param name="organizationType"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="applyUserName"></param>
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
            Task<List<ShopApplyMentOrder>> GetPage(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, 
            string accountType, string wxMerchantState, string organizationType,string applyStartTime, string applyEndTime, string applyUserName, string channel,
            string shopAccountId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="platAccountId"></param>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
        /// <param name="shopId"></param>
        /// <param name="mchId"></param>
        /// <param name="accountType"></param>
        /// <param name="wxMerchantState"></param>
        /// <param name="organizationType"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="applyUserName"></param>
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        Task<long> GetTotalCount(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType,
            string wxMerchantState, string organizationType,string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId);

        /// <summary>
        /// 删除进件工单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        Task<bool> DeleteShopApplyMentOrder(long shopAccountId);
    }
}
