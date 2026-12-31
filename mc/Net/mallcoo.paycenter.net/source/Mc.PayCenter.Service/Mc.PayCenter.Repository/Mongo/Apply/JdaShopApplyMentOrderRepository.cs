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
    /// 京东进件工单仓储
    /// </summary>
    [DependencyIoc(typeof(IJdaShopApplyMentOrderRepository))]
    public class JdaShopApplyMentOrderRepository : PayCenterBaseRepository<JdaShopApplyMentOrder, long>, IJdaShopApplyMentOrderRepository
    {
        /// <summary>
        /// 根据Id获取进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentOrder> GetOrderByShopAccountId(long accountId)
        {
            var filter = Filter.Where(l => l.ShopAccountId == accountId && l.IsDel == false);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 获取未完结状态的进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<JdaShopApplyMentOrder>> GetUnFinishedOrderList()
        {
            var filter = Filter.Where(l => l.JdAMerchantState != Enum.MerchantState.PASS && l.IsDel == false && !string.IsNullOrEmpty(l.ChannelOrderId));
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 获取进件渠道所有的进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<JdaShopApplyMentOrder>> GetAllApplyMentOrderList(ApplyChannelType channel)
        {
            var filter = Filter.Where(l => l.IsDel == false && !string.IsNullOrEmpty(l.ChannelOrderId) && l.JdAMerchantState != Enum.MerchantState.PASS);
            return await base.GetListAsync(filter);
        }


        /// <summary>
        /// 更新进件工单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateApplyMentState(JdaShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(JdaShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.JdAMerchantState, order.JdAMerchantState)
                .Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.RejectReason, order.RejectReason);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 进件工单成功处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateSuccessState(JdaShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Eq(nameof(JdaShopApplyMentOrder.ID), order.ID);
            var update = Update.Set(l => l.JdAMerchantState, order.JdAMerchantState)
                .Set(l => l.ApplySuccessTime, DateTime.Now)
                .Set(l => l.WhiteBillMchId, order.WhiteBillMchId)
                .Set(l => l.WhiteBillVerifyState, order.WhiteBillVerifyState)
                .Set(l => l.UpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取已进件成功过的工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<JdaShopApplyMentOrder>> GetFinishedOrderList()
        {
            var typeList = new ShopApplyType[] { ShopApplyType.None, ShopApplyType.Add };

            var filter = Filter.Where(l => l.ApplyBusinessStatus == Enum.ApplyBusinessStatus.Normal && l.IsDel == false 
            && typeList.Contains(l.ApplyType)
            && !string.IsNullOrEmpty(l.ChannelOrderId));
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 查询所有的进件工单
        /// </summary>
        /// <returns></returns>
        public async Task<List<JdaShopApplyMentOrder>> QueryJdaApplyMentOrderList()
        {
            var filter = Filter.Where(l => l.IsDel == false);
            return await base.GetListAsync(filter);
        }
        /// <summary>
        /// 同步工单Pos信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task SyncHeLiPosApplyOrder(JdaShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Where(l => l.ShopAccountId == order.ShopAccountId && l.IsDel == false);
            var update = Update.Set(l => l.HeLiPosVerifyState, JdAVerifyState.Pass)
                .Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.AddtionalApplyChannels, order.AddtionalApplyChannels)
                .Set(l => l.JdAMerchantState, order.JdAMerchantState)
                .Set(l => l.HeLiPosBatchId, order.HeLiPosMchId);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 同步工单Qr信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task SyncHeLiQrApplyOrder(JdaShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Where(l => l.ShopAccountId == order.ShopAccountId && l.IsDel == false);
              var update = Update.Set(l => l.HeLiQrVerifyState, order.HeLiQrVerifyState)
                .Set(l => l.JdAMerchantState, order.JdAMerchantState)
                .Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.AddtionalApplyChannels, order.AddtionalApplyChannels)
                .Set(l => l.HeLiQrBatchId, order.HeLiQrBatchId);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 同步工单白条信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task SyncWhiteBillApplyOrder(JdaShopApplyMentOrder order)
        {
            //MerchantState
            var filter = Filter.Where(l => l.ShopAccountId == order.ShopAccountId && l.IsDel == false);
            var update = Update.Set(l => l.WhiteBillVerifyState,order.WhiteBillVerifyState)
                .Set(l => l.UpdateTime, DateTime.Now)
                .Set(l => l.AddtionalApplyChannels, order.AddtionalApplyChannels)
                .Set(l => l.WhiteBillBatchId, order.WhiteBillBatchId)
                .Set(l => l.JdAMerchantState, order.JdAMerchantState);
            await this.UpdateOneAsync(filter, update);
        }

    }
}
