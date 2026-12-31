using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;
using NLog.Filters;
using System.Linq;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 团购分账明细仓储
    /// </summary>
    [DependencyIoc(typeof(TuanShareDetailRepository))]
    public class TuanShareDetailRepository : BaseRepository_Mongo<TuanShareDetail, string>
    {

        // <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<TuanShareDetail> filter;


        public async Task<Tuple<List<TuanShareDetail>, long>> GetShareList(long mallID, string beginOrderTime, string endOrderTime , string beginPayTime , string endPayTime ,
            string beginShareSuccessTime , string endShareSuccessTime , string tuanId , string tuanOrderId , string userMobile ,
            string shareStatus , string withdrawStatus, string couponStatus , string tuanShareOrderId , string userId , int pageIndex, int pageSize)
        {
            long count = await GetFilter(mallID, beginOrderTime, endOrderTime, beginPayTime, endPayTime, beginShareSuccessTime, endShareSuccessTime, tuanId, tuanOrderId, userMobile, shareStatus,
                withdrawStatus, couponStatus, tuanShareOrderId, userId);
            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<TuanShareDetail>, long>(list, count);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="beginOrderTime"></param>
        /// <param name="endOrderTime"></param>
        /// <param name="beginPayTime"></param>
        /// <param name="endPayTime"></param>
        /// <param name="beginShareSuccessTime"></param>
        /// <param name="endShareSuccessTime"></param>
        /// <param name="tuanId"></param>
        /// <param name="tuanOrderId"></param>
        /// <param name="userMobile"></param>
        /// <param name="shareStatus"></param>
        /// <param name="withdrawStatus"></param>
        /// <param name="couponStatus"></param>
        /// <param name="tuanShareOrderId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<long> GetFilter(long mallID, string beginOrderTime = "", string endOrderTime = "", string beginPayTime = "", string endPayTime = "", 
            string beginShareSuccessTime = "", string endShareSuccessTime = "",string tuanId = "", string tuanOrderId = "", string userMobile = "",
            string shareStatus = "",string withdrawStatus = "", string couponStatus = "", string tuanShareOrderId = "", string userId = "")
        {
            List<FilterDefinition<TuanShareDetail>> filterList = new List<FilterDefinition<TuanShareDetail>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID));
            if (!string.IsNullOrEmpty(beginOrderTime))
            {
                filterList.Add(Filter.Where(x => x.OrderTime >= DateTime.Parse(beginOrderTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(endOrderTime))
            {
                filterList.Add(Filter.Where(x => x.OrderTime <= DateTime.Parse(endOrderTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(beginPayTime))
            {
                filterList.Add(Filter.Where(x => x.PayTime >= DateTime.Parse(beginPayTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(endPayTime))
            {
                filterList.Add(Filter.Where(x => x.PayTime <= DateTime.Parse(endPayTime + " 23:59:59")));
            }

            if (!string.IsNullOrEmpty(beginShareSuccessTime))
            {
                filterList.Add(Filter.Where(x => x.ShareSuccessTime >= DateTime.Parse(beginShareSuccessTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(endShareSuccessTime))
            {
                filterList.Add(Filter.Where(x => x.ShareSuccessTime <= DateTime.Parse(endShareSuccessTime + " 23:59:59")));
            }

            if (!string.IsNullOrEmpty(userMobile))
            {
                filterList.Add(Filter.Where(x => x.UserMobile == userMobile));
            }
            if (!string.IsNullOrEmpty(userId))
            {
                filterList.Add(Filter.Where(x => x.UserId == long.Parse(userId)));
            }
            if (!string.IsNullOrEmpty(tuanShareOrderId))
            {
                filterList.Add(Filter.Where(x => x.TuanShareOrderId == tuanShareOrderId));
            }
            if (!string.IsNullOrEmpty(tuanOrderId))
            {
                filterList.Add(Filter.Where(x => x.TuanOrderId == tuanOrderId));
            }
            if (!string.IsNullOrEmpty(tuanId))
            {
                filterList.Add(Filter.Where(x => x.TuanId == long.Parse(tuanId)));
            }

            if (!string.IsNullOrEmpty(withdrawStatus))
            {
                filterList.Add(Filter.Where(x => x.WithdrawStatus == (TuanWithdrawStatus)int.Parse(withdrawStatus)));
            }

            if (!string.IsNullOrEmpty(couponStatus))
            {
                filterList.Add(Filter.Where(x => x.CouponStatus == (TuanCouponUseStatus)int.Parse(couponStatus)));
            }

            if (!string.IsNullOrEmpty(shareStatus))
            {
                filterList.Add(Filter.Where(x => x.ShareStatus == (TuanShareStatus)int.Parse(shareStatus)));
            }
            filter = Filter.And(filterList);
            return await base.CountAsync(filter: filter);
        }
    }
}
