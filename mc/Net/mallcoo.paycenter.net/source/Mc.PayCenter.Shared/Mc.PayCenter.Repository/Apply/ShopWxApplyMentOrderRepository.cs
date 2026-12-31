using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 微信进件工单仓储（商圈收付通）
    /// </summary>
    [DependencyIoc(typeof(ShopWxApplyMentOrderRepository))]
    public class ShopWxApplyMentOrderRepository : BaseRepositoryAsync<ShopWxApplyMentOrder, long>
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
        /// 根据进件工单ID获取进件工单
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentOrder> GetOrderByApplyMentOrderId(string applyMentOrderId)
        {
            var filter = Filter.Where(x => x.ApplyMentOrderId == applyMentOrderId && x.IsDel == false);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 分页获取微信商圈收付通进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="platAccountId"></param>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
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
        public async Task<Tuple<List<ShopWxApplyMentOrder>, long>> GetWxCircleApplyOrderPage(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType,
            string wxMerchantState, string organizationType,string applyStartTime, string applyEndTime, string applyUserName, ApplyCategories applyCategories, string shopAccountId, int pageIndex, int pageSize)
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
                    filter = Filter.And(filter,Filter.Where(x => x.MallId == mallId));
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
            var count = await CountAsync(filter);
            return new Tuple<List<ShopWxApplyMentOrder>, long>(list, count);
        }

        /// <summary>
        /// 删除进件工单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteShopWxApplyMentOrder(long shopAccountId,ApplyCategories applyCategories)
        {
            UpdateDefinitionBuilder<ShopWxApplyMentOrder> Update = new UpdateDefinitionBuilder<ShopWxApplyMentOrder>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.AccountId == shopAccountId && x.IsDel == false && x.ApplyCategories == applyCategories, update: update)) != null;
            return result;
        }
    }
}
