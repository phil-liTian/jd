using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IShopApplyMentOrderRepository))]
    public class ShopApplyMentOrderRepository : PayCenterBaseRepository<ShopApplyMentOrder, long>, IShopApplyMentOrderRepository
    {

        public async Task UpdateApplyMentState(ShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.WxMerchantState, order.WxMerchantState)
                .Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.RejectReason, order.RejectReason);
            await this.UpdateOneAsync(filter, update);
        }


        public async Task UpdateSuccessState(ShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.WxMerchantState, order.WxMerchantState)
                .Set(l => l.ApplySuccessTime, DateTime.Now)
                .Set(l => l.MchId, order.MchId)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        ///// <summary>
        ///// 获取进件工单
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <returns></returns>
        //public async Task<ShopApplyMentOrder> GetOrderByApplyMentOrderId(string applyOrderId)
        //{
        //    var filter = Filter.Where(l => l.ApplyMentOrderId == applyOrderId);
        //    return await base.GetAsync(filter);
        //}

        /// <summary>
        /// 根据商户支付账号Id获取进件订单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetOrderByShopAccountId(long accountId)
        {
            var filter = Filter.Where(l => l.ShopAccountId == accountId && l.IsDel == false);
            return await base.GetAsync(filter);
        }


        /// <summary>
        /// 获取未完结状态的进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetUnFinishedOrderList()
        {
            var filter = Filter.Where(l => l.WxMerchantState != Enum.MerchantState.Finish && l.IsDel == false);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 获取进件渠道所有的进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetAllMentOrderList(ApplyMentChannel channel)
        {
            var filter = Filter.Where(l => l.Channel == channel && l.IsDel == false);
            return await base.GetListAsync(filter);
        }


        /// <summary>
        /// 查询进件工单完结后，需要修改结算信息的工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetFinishedOrderSettlementList(string applyEndTime)
        {
            DateTime endTime = DateTime.Now;
            if (DateTime.TryParse(applyEndTime, out endTime))
            {
                var filter = Filter.Where(l => l.WxMerchantState == Enum.MerchantState.Finish && l.ApplyTime < endTime && l.IsDel == false);
                return await base.GetListAsync(filter);
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 设置进件工单已同步
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateOperateSyncState(ShopApplyMentOrder order)
        {
            var filter = Filter.Eq(nameof(ShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.IsOperatedSync, true)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        //修改进件工单结算信息状态
        public async Task UpdateSettleMentStatus(ShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.SettleMentStatus, order.SettleMentStatus)
                .Set(l => l.SettleMentAuditDetail, order.SettleMentAuditDetail)
                .Set(l => l.ApplicationNo, order.ApplicationNo)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 重置进件刷数据()
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateApplyMentOrderData(ShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(ShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.IsDel, false)
                .Set(l => l.PlatformAccountID, order.PlatformAccountID)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取所有进件工单
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetAllList(ApplyMentChannel channel)
        {
            var filter = Filter.Where(l => l.Channel == channel);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 获取进件成功工单列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetAllFinishOrders()
        {
            var filter = Filter.Where(l => l.IsDel == false && l.WxMerchantState == Enum.MerchantState.Finish);

            var projection =
           Projection.Include(nameof(ShopApplyMentOrder.ID)).Include(nameof(ShopApplyMentOrder.MchId)).Include(nameof(ShopApplyMentOrder.MallId));
            return await base.GetListAsync(filter, projection);
        }
        /// <summary>
        /// 查询微信进件工单列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> QueryWxApplyOrderList()
        {
            var filter = Filter.Where(l => l.IsDel == false);
            return await base.GetListAsync(filter);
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
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType, string wxMerchantState, string organizationType,
   string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId)
        {
            var filter = Filter.Where(x => x.IsDel == false);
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
                if (long.TryParse(shopAccountId, out accountId) && accountId > 0)
                {
                    filter = Filter.And(filter,
                                 Filter.Where(x => x.ShopAccountId == accountId));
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
        /// <param name="channel"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrder>> GetPage(long mallId, long platAccountId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType, string wxMerchantState, string organizationType,
   string applyStartTime, string applyEndTime, string applyUserName, string channel, string shopAccountId, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(x => x.IsDel == false);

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
                if (long.TryParse(shopAccountId, out accountId) && accountId > 0)
                {
                    filter = Filter.And(filter,
                                 Filter.Where(x => x.ShopAccountId == accountId));
                }
            }
            var sort = Sort.Descending(nameof(ShopApplyMentOrder.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return list;

        }

        /// <summary>
        /// 删除进件工单
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteShopApplyMentOrder(long shopAccountId)
        {
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsDel, true);
            var result = await (UpdateManyAsync(filterExp: x => x.ShopAccountId == shopAccountId && x.IsDel == false, update: update)) != null;
            return result;
        }
    }
}
