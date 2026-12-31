using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.Subsidy;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo.Subsidy
{
    [DependencyIoc(typeof(ISubsidyCombineOrderRepository))]
    internal class SubsidyCombineOrderRepository : PayCenterBaseRepository<SubsidyCombineOrder, string>, ISubsidyCombineOrderRepository
    {
        /// <summary>
        /// 更新补差订单信息，若不存在则新增，若存在则更新金额
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCombineOrder(SubsidyCombineOrder order, SubsidyCombineOrder orgOrder)
        {
            //更新金额
            UpdateDefinitionBuilder<SubsidyCombineOrder> Update = new UpdateDefinitionBuilder<SubsidyCombineOrder>();
            var update = Update.Inc(x => x.Amount, order.Amount)
                .Inc(x => x.CanReturnSubsidyAmount, order.CanReturnSubsidyAmount)
                .Inc(x => x.Version, 1);
            return await this.FindOneAndUpdateAsync(filterExp: x => x.ID == orgOrder.ID && x.Version == orgOrder.Version, update);
        }

        /// <summary>
        /// 查询补差订单信息，从主库查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<SubsidyCombineOrder> FindCombineOrderById(string orderId)
        {
            var filter = Filter.Eq(nameof(SubsidyCombineOrder.ID), orderId);
            return await this.GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 查询补差订单信息，从主库查询
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<SubsidyCombineOrder> GetNeedCombineOrderById(string orderId)
        {
            var filter = Filter.Eq(nameof(SubsidyCombineOrder.ID), orderId)
                & Filter.Eq(nameof(SubsidyCombineOrder.SubsidyCombineStatus), SubsidyCombineStatus.SubsidyWait);
            return await this.GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
