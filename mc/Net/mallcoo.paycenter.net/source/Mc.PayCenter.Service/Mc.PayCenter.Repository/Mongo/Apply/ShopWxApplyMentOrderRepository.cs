using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 微信商户进件工单（商圈收付通）
    /// </summary>
    [DependencyIoc(typeof(IShopWxApplyMentOrderRepository))]
    public class ShopWxApplyMentOrderRepository : PayCenterBaseRepository<ShopWxApplyMentOrder, long>, IShopWxApplyMentOrderRepository
    {
        /// <summary>
        /// 获取进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentOrder> GetOrderByAccountIdAndCategories(long accountId, ApplyCategories applyCategories)
        {
            var filter = Filter.Where(l => l.AccountId == accountId && l.IsDel == false && l.ApplyCategories == applyCategories);
            return await base.GetAsync(filter);
        }
        /// <summary>
        /// 进件成功
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateSuccessState(ShopWxApplyMentOrder order)
        {
            var filter = Filter.Eq(nameof(ShopWxApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.WxMerchantState, order.WxMerchantState)
                .Set(l => l.ApplySuccessTime, DateTime.Now)
                .Set(l => l.MchId, order.MchId)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 更新进件状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateApplyMentState(ShopWxApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopWxApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.WxMerchantState, order.WxMerchantState)
                .Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.RejectReason, order.RejectReason);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取未完结状态的进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopWxApplyMentOrder>> GetUnFinishedOrderList(ApplyCategories applyCategories)
        {
            var filter = Filter.Where(l => l.WxMerchantState != Enum.MerchantState.Finish && l.IsDel == false && l.ApplyCategories== applyCategories);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 修改进件工单结算信息状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateSettleMentStatus(ShopWxApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopWxApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.SettleMentStatus, order.SettleMentStatus)
                .Set(l => l.SettleMentAuditDetail, order.SettleMentAuditDetail)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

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
        public async Task<long> GetTotalCount(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType,
            string wxMerchantState, string organizationType, string applyStartTime, string applyEndTime, string applyUserName, ApplyCategories applyCategories, string shopAccountId)
        {
            var filter = Filter.Where(x => x.IsDel == false && x.ApplyCategories == applyCategories);
            if (mallId > 0)
            {
                if (platAccountId > 0)
                {
                    filter = Filter.And(filter, Filter.Or(
                     Filter.Where(x => x.MallId == mallId), Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(x => x.MallId == mallId));
                }
            }
            if (shopId > 0)
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopId == shopId));

            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopName.Contains(shopName)));
            if (!string.IsNullOrEmpty(applyMentOrderId))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyMentOrderId == applyMentOrderId));
            if (!string.IsNullOrEmpty(mchId))
                filter = Filter.And(filter,
                     Filter.Where(x => x.MchId == mchId));
            if (!string.IsNullOrEmpty(accountType))
                filter = Filter.And(filter,
                    Filter.Where(x => x.AccountType == (MerchantAccountType)int.Parse(accountType)));
            if (!string.IsNullOrEmpty(organizationType))
                filter = Filter.And(filter,
                    Filter.Where(x => x.OrganizationType == (OrganizationType)int.Parse(organizationType)));
            if (!string.IsNullOrEmpty(wxMerchantState))
                filter = Filter.And(filter,
                    Filter.Where(x => x.WxMerchantState == (MerchantState)int.Parse(wxMerchantState)));
            if (!string.IsNullOrEmpty(applyStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(applyStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.ApplyTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(applyEndTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(applyEndTime, out endTime))
                {
                    endTime = endTime.AddDays(1);
                    filter = Filter.And(filter,
                 Filter.Where(x => x.ApplyTime < endTime));
                }
            }
            if (!string.IsNullOrEmpty(applyUserName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyUserName == applyUserName));

            if (!string.IsNullOrEmpty(shopAccountId))
            {
                long accountId = 0;
                if (long.TryParse(shopAccountId, out accountId) && accountId > 0)
                {
                    filter = Filter.And(filter,
                                 Filter.Where(x => x.AccountId == accountId));
                }
            }
            return await this.CountAsync(filter);
        }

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
        public async Task<List<ShopWxApplyMentOrder>> GetWxCircleApplyOrderPage(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType,
            string wxMerchantState, string organizationType, string applyStartTime, string applyEndTime, string applyUserName, ApplyCategories applyCategories, string shopAccountId, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.IsDel == false && x.ApplyCategories == applyCategories);
            if (mallId > 0)
            {
                if (platAccountId > 0)
                {
                    filter = Filter.And(filter, Filter.Or(
                     Filter.Where(x => x.MallId == mallId), Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(x => x.MallId == mallId));
                }
            }
            if (shopId > 0)
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopId == shopId));

            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopName.Contains(shopName)));
            if (!string.IsNullOrEmpty(applyMentOrderId))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyMentOrderId == applyMentOrderId));
            if (!string.IsNullOrEmpty(mchId))
                filter = Filter.And(filter,
                     Filter.Where(x => x.MchId == mchId));
            if (!string.IsNullOrEmpty(accountType))
                filter = Filter.And(filter,
                    Filter.Where(x => x.AccountType == (MerchantAccountType)int.Parse(accountType)));
            if (!string.IsNullOrEmpty(organizationType))
                filter = Filter.And(filter,
                    Filter.Where(x => x.OrganizationType == (OrganizationType)int.Parse(organizationType)));
            if (!string.IsNullOrEmpty(wxMerchantState))
                filter = Filter.And(filter,
                    Filter.Where(x => x.WxMerchantState == (MerchantState)int.Parse(wxMerchantState)));
            if (!string.IsNullOrEmpty(applyStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(applyStartTime, out beginTime))
                {
                    filter = Filter.And(filter,
                       Filter.Where(x => x.ApplyTime >= beginTime));
                }
            }
            if (!string.IsNullOrEmpty(applyEndTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(applyEndTime, out endTime))
                {
                    endTime = endTime.AddDays(1);
                    filter = Filter.And(filter,
                 Filter.Where(x => x.ApplyTime < endTime));
                }
            }
            if (!string.IsNullOrEmpty(applyUserName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyUserName == applyUserName));

            if (!string.IsNullOrEmpty(shopAccountId))
            {
                long accountId = 0;
                if (long.TryParse(shopAccountId, out accountId) && accountId > 0)
                {
                    filter = Filter.And(filter,
                                 Filter.Where(x => x.AccountId == accountId));
                }
            }
            var sort = Sort.Descending(nameof(ShopWxApplyMentOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return list;

        }

    }
}
