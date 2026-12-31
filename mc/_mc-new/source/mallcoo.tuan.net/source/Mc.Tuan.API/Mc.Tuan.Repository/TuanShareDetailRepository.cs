using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Share;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;
using NLog.Filters;

namespace Mc.Tuan.Repository
{
    /// <summary>
    /// 分账明细仓储
    /// </summary>
    [DependencyIoc(typeof(ITuanShareDetailRepository))]
    public class TuanShareDetailRepository : BaseRepository_Mongo<TuanShareDetail, string>, ITuanShareDetailRepository
    {
        /// <summary>
        /// 同步插入或者更改分账明细
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public bool InsertOrUpdateSync(TuanShareDetail detail, bool isUpsert = false)
        {
            var filter = Filter.Eq(nameof(TuanShareDetail.ID), detail.ID);
            return base.FindOneAndUpdate(filter, detail, isUpsert) != null;
        }


        /// <summary>
        /// 异步插入或者更改分账明细
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateAsync(TuanShareDetail detail, bool isUpsert = false)
        {
            var filter = Filter.Eq(nameof(TuanShareDetail.ID), detail.ID);
            return await base.FindOneAndUpdateAsync(filter, detail, isUpsert) != null;
        }



        public TuanShareDetail GetByIdSync(string detailId)
        {
            return base.Get(detailId);
        }

        /// <summary>
        /// 根据订单号获取分账明细列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanOrderId"></param>
        /// <param name="isNeedPrimary">是否读取主库</param>
        /// <returns></returns>
        public List<TuanShareDetail> GetListByTuanOrderIdSync(long mallId, string tuanOrderId,bool isNeedPrimary = false)
        {
            var filter = Filter.Eq(nameof(TuanShareDetail.MallId), mallId)
                        & Filter.Eq(nameof(TuanShareDetail.TuanOrderId), tuanOrderId);
            if (!isNeedPrimary)
            {
                return GetList(filter: filter);
            }
            return GetList(filter: filter, readPreference: ReadPreference.Primary);
        }


        /// <summary>
        /// 根据订单号异步获取分账明细列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanOrderId"></param>
        /// <param name="isPrimary">是否需要读取主库</param>
        /// <returns></returns>
        public async Task<List<TuanShareDetail>> GetListByTuanOrderId(long mallId, string tuanOrderId, bool isNeedPrimary = false)
        {
            var filter = Filter.Eq(nameof(TuanShareDetail.MallId), mallId)
                        & Filter.Eq(nameof(TuanShareDetail.TuanOrderId), tuanOrderId);
            if (!isNeedPrimary)
            {
                return await GetListAsync(filter: filter);
            }
            return await base.GetListAsync(filter: filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 根据团购分账单号获取分账明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanShareOrderId"></param>
        /// <returns></returns>
        public async Task<TuanShareDetail> GetByTuanShareOrderIdAsync(long mallId, string tuanShareOrderId)
        {
            var filter = Filter.Eq(nameof(TuanShareDetail.MallId), mallId)
                        & Filter.Eq(nameof(TuanShareDetail.TuanShareOrderId), tuanShareOrderId);
            return await base.GetAsync(filter: filter);
        }




        /// <summary>
        /// 查询分账明细导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<TuanShareDetail>> GetOrderDetailsByQueryModel(ShareProfitListQueryModel model, int pageIndex, int limit)
        {
            List<FilterDefinition<TuanShareDetail>> filterList = new List<FilterDefinition<TuanShareDetail>>();
            filterList.Add(Filter.Where(x => x.MallId == model.MallID));
            if (!string.IsNullOrEmpty(model.BeginOrderTime))
            {
                filterList.Add(Filter.Where(x => x.OrderTime >= DateTime.Parse(model.BeginOrderTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(model.EndOrderTime))
            {
                filterList.Add(Filter.Where(x => x.OrderTime <= DateTime.Parse(model.EndOrderTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(model.BeginPayTime))
            {
                filterList.Add(Filter.Where(x => x.PayTime >= DateTime.Parse(model.BeginPayTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(model.EndPayTime))
            {
                filterList.Add(Filter.Where(x => x.PayTime <= DateTime.Parse(model.EndPayTime + " 23:59:59")));
            }

            if (!string.IsNullOrEmpty(model.BeginShareSuccessTime))
            {
                filterList.Add(Filter.Where(x => x.ShareSuccessTime >= DateTime.Parse(model.BeginShareSuccessTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(model.EndShareSuccessTime))
            {
                filterList.Add(Filter.Where(x => x.ShareSuccessTime <= DateTime.Parse(model.EndShareSuccessTime + " 23:59:59")));
            }

            if (!string.IsNullOrEmpty(model.UserMobile))
            {
                filterList.Add(Filter.Where(x => x.UserMobile == model.UserMobile));
            }
            if (!string.IsNullOrEmpty(model.UserId))
            {
                filterList.Add(Filter.Where(x => x.UserId == long.Parse(model.UserId)));
            }
            if (!string.IsNullOrEmpty(model.TuanShareOrderId))
            {
                filterList.Add(Filter.Where(x => x.TuanShareOrderId == model.TuanShareOrderId));
            }
            if (!string.IsNullOrEmpty(model.TuanOrderId))
            {
                filterList.Add(Filter.Where(x => x.TuanOrderId == model.TuanOrderId));
            }
            if (!string.IsNullOrEmpty(model.TuanId))
            {
                filterList.Add(Filter.Where(x => x.TuanId == long.Parse(model.TuanId)));
            }

            if (!string.IsNullOrEmpty(model.WithdrawStatus))
            {
                filterList.Add(Filter.Where(x => x.WithdrawStatus == (TuanWithdrawStatus)int.Parse(model.WithdrawStatus)));
            }

            if (!string.IsNullOrEmpty(model.CouponStatus))
            {
                filterList.Add(Filter.Where(x => x.CouponStatus == (TuanCouponUseStatus)int.Parse(model.CouponStatus)));
            }

            if (!string.IsNullOrEmpty(model.ShareStatus))
            {
                filterList.Add(Filter.Where(x => x.ShareStatus == (TuanShareStatus)int.Parse(model.ShareStatus)));
            }
            var filter = Filter.And(filterList);

            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), limit, pageIndex * limit);
            return list;
        }

    }
}
