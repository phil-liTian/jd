using Google.Protobuf.WellKnownTypes;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPayOrderExtendRepository))]
    public class PayOrderExtendRepository : PayCenterBaseRepository<PayOrderExtend, String>, IPayOrderExtendRepository
    {
        /// <summary>
        /// 小程序支付，支付订单扩展表中填入appid
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task FillInAppId(string orderId, string appid)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), orderId);
            var update = Update.Set(nameof(PayOrderExtend.AppId), appid);
            await this.FindOneAndUpdateAsync(filter, update, true);
        }


        /// <summary>
        /// 填入流水
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task FillInFlowId(string orderId, string appid)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), orderId);
            var update = Update.Set(nameof(PayOrderExtend.FlowId), appid);
            await this.FindOneAndUpdateAsync(filter, update, true);
        }

        /// <summary>
        /// 填充GoodsTag
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public async Task FillInGoodsTagExtend(string orderId, GoodsTagExtend extend)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), orderId);
            var update = Update.Set(nameof(PayOrderExtend.GoodsTagExtend), extend)
                .Set(nameof(PayOrderExtend.UsedFavourStatus), UsedFavourStatus.Reduced);
            await this.FindOneAndUpdateAsync(filter, update, false);
        }

        /// <summary>
        /// 变更GoodsTag使用状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdateGoodsTagUsedStatus(string orderId, UsedFavourStatus status)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), orderId);
            var update = Update
                .Set(nameof(PayOrderExtend.UsedFavourStatus), status);
            await this.FindOneAndUpdateAsync(filter, update, false);
        }


        /// <summary>
        /// 查询当前合单内所有的支付渠道
        /// </summary>
        /// <param name="combineOrderId"></param>
        /// <returns></returns>
        public async Task<List<PayOrderExtend>> GetOrderExtendByCombineOrderId(string combineOrderId)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.CombineOrderId), combineOrderId);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 合并订单支付相关数据写入订单相关表中
        /// </summary>
        /// <param name="combineOrderId"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        public async Task UpdateMsg(string combineOrderId, PayOrderExtend orderExtend)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.CombineOrderId), combineOrderId);
            var update = Update.Set(nameof(PayOrderExtend.AppId), orderExtend.AppId)
                .Set(nameof(PayOrderExtend.SPAccountId), orderExtend.SPAccountId);
            await this.UpdateManyAsync(filter, update, true);
        }
        /// <summary>
        /// 根据订单ID列表获取订单扩展列表
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public async Task<List<PayOrderExtend>> GetByIds(IEnumerable<string> oids)
        {
            var filter = Filter.In(nameof(PayOrderExtend.ID), oids);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 计算可回退补差金额
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="subsidyReturnAmount"></param>
        /// <returns></returns>
        public async Task<bool> ReduceSubsidyAmount(string payOrderId, decimal subsidyReturnAmount)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId)
                & Filter.Gte(nameof(PayOrderExtend.SubsidyExtend) + "." + nameof(SubsidyExtend.SubsidyReturnableAmonut), Convert.ToInt64(subsidyReturnAmount * 100));
            var update = Update.Inc(nameof(PayOrderExtend.SubsidyExtend) + "." + nameof(SubsidyExtend.SubsidyReturnableAmonut), -Convert.ToInt64(subsidyReturnAmount * 100));
            var result = await this.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }

        /// <summary>
        /// 回滚补差金额
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="subsidyReturnAmount"></param>
        /// <returns></returns>
        public async Task<bool> RollbackSubsidyAmount(string payOrderId, long subsidyReturnAmount)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Inc(nameof(PayOrderExtend.SubsidyExtend) + "." + nameof(SubsidyExtend.SubsidyReturnableAmonut), subsidyReturnAmount);
            var result = await this.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }


        /// <summary>
        /// 将订单置为可以进行补差
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task CanFinishSharing(string payOrderId)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.CanFinishSharing), true);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 可以进行分账
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task CanBeginSharing(string payOrderId)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.CanBeginSharing), true);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 可以进行批量分账
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task CanBeginBatchSharing(List<string> payOrderIds)
        {
            var filter = Filter.In(nameof(PayOrderExtend.ID), payOrderIds);
            var update = Update.Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.CanBeginSharing), true);
            return this.UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 根据订单号查询订单扩展表，读取主库
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<PayOrderExtend> GetOrderExtendByOrderId(string orderId)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), orderId);
            return await this.GetAsync(filter, readPreference: ReadPreference.Primary);
        }


        /// <summary>
        /// 全部资金解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task AllSharingUnfreeze(string payOrderId)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Set(nameof(PayOrderExtend.SubsidyExtend) + "." + nameof(SubsidyExtend.SubsidyUnFreeze), true)
                .Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.CommissionUnFreeze), true)
                .Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.ShopPaymentUnFreeze), true)
                .Set(nameof(PayOrderExtend.UnfreezeTime) , DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 补差解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task SubsidyUnfreeze(string payOrderId)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Set(nameof(PayOrderExtend.SubsidyExtend) + "." + nameof(SubsidyExtend.SubsidyUnFreeze), true);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 收款分账解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task ShopPaymentUnfreeze(string payOrderId, PayOrderExtend payOrderExtend)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.ShopPaymentUnFreeze), true);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 抽佣分账解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public Task CommissionUnfreeze(string payOrderId, PayOrderExtend payOrderExtend)
        {
            var filter = Filter.Eq(nameof(PayOrderExtend.ID), payOrderId);
            var update = Update.Set(nameof(PayOrderExtend.SharingExtend) + "." + nameof(SharingExtend.CommissionUnFreeze), true);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        public Task<PayOrderExtend> DeleteAllInShringExtend(string payOrderId)
        {
            return this.FindOneAndDeleteAsync(t=> t.ID == payOrderId && t.IgnoreSharingForAllIn,writeConcern: WriteConcern.Acknowledged);
        }
    }
}
