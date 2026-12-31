using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo.Sharing
{
    [DependencyIoc(typeof(ISharingCombineProfitOrderRepository))]
    public class SharingCombineProfitOrderRepository : PayCenterBaseRepository<SharingCombineProfitOrder, string>, ISharingCombineProfitOrderRepository
    {
        /// <summary>
        /// 更新分账订单信息，若不存在则新增，若存在则更新金额
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCombineOrder(SharingCombineProfitOrder order, SharingCombineProfitOrder orgOrder)
        {
            //更新金额
            UpdateDefinitionBuilder<SharingCombineProfitOrder> Update = new UpdateDefinitionBuilder<SharingCombineProfitOrder>();
            var update = Update.Inc(x => x.Amount, order.Amount)
                .Inc(x => x.RefundableAmonut, order.RefundableAmonut)
                .Inc(x => x.Version, 1);
            return await this.FindOneAndUpdateAsync(filterExp: x => x.ID == orgOrder.ID && x.Version == orgOrder.Version, update);
        }

        /// <summary>
        /// 查询分账订单信息，从主库查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<SharingCombineProfitOrder> FindCombineOrderById(string orderId)
        {
            var filter = Filter.Eq(nameof(SharingCombineProfitOrder.ID), orderId);
            return await this.GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 查询分账订单信息，从主库查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<SharingCombineProfitOrder> GetNeedCombineOrderById(string orderId)
        {
            var filter = Filter.Eq(nameof(SharingCombineProfitOrder.ID), orderId)
                & Filter.Eq(nameof(SharingCombineProfitOrder.ShareStatus), SharingProfitStatus.WaitShare);
            return await this.GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
