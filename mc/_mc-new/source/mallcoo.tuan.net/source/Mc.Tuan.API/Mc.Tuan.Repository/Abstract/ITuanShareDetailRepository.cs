using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.Tuan;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 团购分账明细接口
    /// </summary>
    public interface ITuanShareDetailRepository
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public bool InsertOrUpdateSync(TuanShareDetail detail, bool isUpsert = false);


        /// <summary>
        /// 异步插入或者更改分账明细
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateAsync(TuanShareDetail detail, bool isUpsert = false);

        /// <summary>
        /// 根据Id同步获取分账明细
        /// </summary>
        /// <param name="detailId"></param>
        /// <returns></returns>
        TuanShareDetail GetByIdSync(string detailId);

        /// <summary>
        /// 根据订单号获取分账明细列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanOrderId"></param>
        /// <param name="isNeedPrimary">是否需要读取主库</param>
        /// <returns></returns>
        List<TuanShareDetail> GetListByTuanOrderIdSync(long mallId, string tuanOrderId, bool isNeedPrimary = false);

        /// <summary>
        /// 根据订单号异步获取分账明细列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanOrderId"></param>
        /// <param name="isNeedPrimary">是否需要读取主库</param>
        /// <returns></returns>
        Task<List<TuanShareDetail>> GetListByTuanOrderId(long mallId, string tuanOrderId, bool isNeedPrimary = false);

        /// <summary>
        /// 根据团购分账单号获取分账明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanShareOrderId"></param>
        /// <returns></returns>
        Task<TuanShareDetail> GetByTuanShareOrderIdAsync(long mallId, string tuanShareOrderId);


        /// <summary>
        /// 查询分账明细导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        Task<List<TuanShareDetail>> GetOrderDetailsByQueryModel(ShareProfitListQueryModel model, int pageIndex, int limit);
    }
}
