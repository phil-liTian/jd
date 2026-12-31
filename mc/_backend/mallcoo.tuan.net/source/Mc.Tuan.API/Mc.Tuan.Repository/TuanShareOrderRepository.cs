using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.Share;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    /// <summary>
    /// 分账单仓储
    /// </summary>
    [DependencyIoc(typeof(ITuanShareOrderRepository))]
    public class TuanShareOrderRepository : BaseRepository_Mongo<TuanShareOrder, string>, ITuanShareOrderRepository
    {
        public bool InsertOrUpdateSync(TuanShareOrder order, bool isUpsert = false)
        {
            return base.FindOneAndUpdate( p=>p.ID== order.ID, order, isUpsert) != null;
        }


        /// <summary>
        /// 异步插入或者更新
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdate(TuanShareOrder order, bool isUpsert = false)
        {
            return await base.FindOneAndUpdateAsync(p => p.ID == order.ID, order, isUpsert) != null;
        }


        /// <summary>
        /// 根据分账Id获取分账单
        /// </summary>
        /// <param name="shareOrderId"></param>
        /// <returns></returns>
        public async Task<TuanShareOrder> GetByShareOrderId(string shareOrderId)
        {
            var filter = Filter.Eq(nameof(TuanShareOrder.ID), shareOrderId);
            return await base.GetAsync(filter);
        }


        /// <summary>
        /// 根据团购订单号异步获取分账单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanOrderId"></param>
        /// <returns></returns>
        public async Task<List<TuanShareOrder>> GetListByTuanOrderId(long mallId, string tuanOrderId)
        {
            var filter = Filter.Eq(nameof(TuanShareOrder.MallId), mallId)
                        & Filter.Eq(nameof(TuanShareOrder.TuanOrderId), tuanOrderId);
            return await base.GetListAsync(filter: filter, readPreference: ReadPreference.Primary);
        }

        public  List<TuanShareOrder> GetListByTuanOrderIdSync(long mallId, string tuanOrderId)
        {
            var filter = Filter.Eq(nameof(TuanShareOrder.MallId), mallId)
                        & Filter.Eq(nameof(TuanShareOrder.TuanOrderId), tuanOrderId);
            return  base.GetList(filter: filter, readPreference: ReadPreference.Primary);
        }
    }
}
