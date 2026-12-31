using Mc.Tuan.Entity.Share;

namespace Mc.Tuan.Repository.Abstract
{
    public interface ITuanShareOrderRepository
    {
        /// <summary>
        /// 根据分账Id获取分账单
        /// </summary>
        /// <param name="shareOrderId"></param>
        /// <returns></returns>
        Task<TuanShareOrder> GetByShareOrderId(string shareOrderId);

        bool InsertOrUpdateSync(TuanShareOrder order, bool isUpsert = false);


        List<TuanShareOrder> GetListByTuanOrderIdSync(long mallId, string tuanOrderId);
        /// <summary>
        /// 根据团购订单号异步获取分账单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanOrderId"></param>
        /// <returns></returns>
        Task<List<TuanShareOrder>> GetListByTuanOrderId(long mallId, string tuanOrderId);

        /// <summary>
        /// 异步插入或者更新
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdate(TuanShareOrder order, bool isUpsert = false);
    }
}
