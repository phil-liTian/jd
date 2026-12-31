using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PayAccountConfig
{

    [DependencyIoc(typeof(ShopApplyMentOrderRepository))]
    public class ShopApplyMentOrderRepository : BaseRepositoryAsync<ShopApplyMentOrder, long>
    {
        /// <summary>
        /// 查询进件工单
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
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
        public async Task<Tuple<List<ShopApplyMentOrder>, long>> GetPage(long mallId,long platAccountId, string applyMentOrderId, string shopName,long shopId, string mchId, string accountType, string wxMerchantState, string organizationType,
   string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x=>x.IsDel==false);

            if (mallId > 0)
            {
                if (platAccountId > 0)
                {
                    filter = Filter.And(filter, Filter.Or(
                                                Filter.Where(x => x.MallId == mallId),
                                                Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)
                                                ));
                }
                else
                {
                    filter = Filter.And(filter,
                             Filter.Where(x => x.MallId == mallId));
                }
            }

            if (shopId > 0)
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopID == shopId));

            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopName.Contains(shopName)));
            if (!string.IsNullOrEmpty(applyMentOrderId))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyMentOrderId == applyMentOrderId));
            if (!string.IsNullOrEmpty(channel))
                filter = Filter.And(filter,
                    Filter.Where(x => x.Channel == (ApplyMentChannel)int.Parse(channel)));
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
                if (long.TryParse(shopAccountId, out accountId)&& accountId>0)
                {
                    filter = Filter.And(filter,
                                 Filter.Where(x => x.ShopAccountId == accountId));
                }
            }
            var sort = Sort.Descending(nameof(ShopApplyMentOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<ShopApplyMentOrder>, long>(list, count);
        }

        /// <summary>
        /// 根据商户支付账号Id获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetOrderByShopAccountId(long shopAccountId)
        {
            var filter = Filter.Where(x=>x.ShopAccountId==shopAccountId && x.IsDel==false);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据多个商户号Id,查询多个进件工单表
        /// </summary>
        /// <param name="shopAccountIds"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetOrderByShopAccountIds(List<long> shopAccountIds)
        {
            var filter = Filter.Where(x => shopAccountIds.Contains(x.ShopAccountId) && x.IsDel==false);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 根据进件工单ID获取进件工单
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetOrderByApplyMentOrderId(string applyMentOrderId)
        {
            var filter = Filter.Where(x=>x.ApplyMentOrderId== applyMentOrderId && x.IsDel==false);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 获取商户进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopApplyMentOrder>, long>> GetShopApplyMentOrderPage(long mallId, long shopAccountId, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x=>x.MallId==mallId&&x.ShopAccountId== shopAccountId && x.IsDel == false);
            var sort = Sort.Descending(nameof(ShopApplyMentOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<ShopApplyMentOrder>, long>(list, count);
        }


        /// <summary>
        /// 删除进件工单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteShopApplyMentOrder(long shopAccountId)
        {
            UpdateDefinitionBuilder<ShopApplyMentOrder> Update = new UpdateDefinitionBuilder<ShopApplyMentOrder>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.ShopAccountId == shopAccountId && x.IsDel == false, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 获取待处理的进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<ShopApplyMentOrder>> GetWaitDoOrdersByMallIdAndApplyTime(long mallId)
        {
            DateTime applyTime = Convert.ToDateTime("2021-06-08 09:36:19");
            var filter = Filter.Where(x => x.MallId == mallId && x.IsDel == false && x.ApplyTime > applyTime);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 获取已进件微信收付通的商场
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<ShopApplyMentOrder>> GetAllJdaOrder()
        {
            var filter = Filter.Where(x => x.IsDel == false && x.MallId > 0);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallId);
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取已提交结算修改进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetSubmittedSettlementOrder()
        {
            var filter = Filter.Where(x => x.IsDel == false && x.SettleMentStatus== ModifySettlementStatus.Submitted);
            return await this.GetListAsync(filter);
        }
    }
}
