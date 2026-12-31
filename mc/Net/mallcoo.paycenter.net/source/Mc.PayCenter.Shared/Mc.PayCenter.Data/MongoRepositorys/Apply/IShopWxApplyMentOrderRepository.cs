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
    /// 微信进件工单仓储(商圈收付通)
    /// </summary>
    public interface IShopWxApplyMentOrderRepository : IMongoRepository<ShopWxApplyMentOrder, long>
    {
        /// <summary>
        /// 获取进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        Task<ShopWxApplyMentOrder> GetOrderByAccountIdAndCategories(long accountId, ApplyCategories applyCategories);

        /// <summary>
        /// 进件成功
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateSuccessState(ShopWxApplyMentOrder order);


        /// <summary>
        /// 更新进件状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateApplyMentState(ShopWxApplyMentOrder order);

        /// <summary>
        /// 获取未完结状态的进件工单
        /// </summary>
        /// <returns></returns>
        Task<List<ShopWxApplyMentOrder>> GetUnFinishedOrderList(ApplyCategories applyCategories);


        /// <summary>
        /// 修改进件工单结算信息状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateSettleMentStatus(ShopWxApplyMentOrder order);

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
        /// <param name="applyCategories"></param>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        Task<long> GetTotalCount(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, 
            string mchId, string accountType,string wxMerchantState, string organizationType, string applyStartTime, 
            string applyEndTime,string applyUserName, ApplyCategories applyCategories, string shopAccountId);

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
        /// <param name="applyCategories"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<List<ShopWxApplyMentOrder>> GetWxCircleApplyOrderPage(long mallId, long platAccountId, string applyMentOrderId, string shopName,
            long shopId, string mchId, string accountType, string wxMerchantState, string organizationType, string applyStartTime,
            string applyEndTime, string applyUserName, ApplyCategories applyCategories, string shopAccountId, int pageIndex, int pageSize);
    }
}
