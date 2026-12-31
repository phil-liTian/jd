using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
namespace Mc.MemberPro.MP.Repository
{
    public class RedeemCodeDetailRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCodeDetail, long>
    {
        /// <summary>
        /// 获取指定ID集合对应的兑换码集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public async Task<List<RedeemCodeDetail>> GetListByIDs(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => x.MallID == mallID && ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.RedeemCode);

            return await GetListAsync(filter, projection);
        }


        /// <summary>
        /// 获取兑换码生成记录列表
        /// </summary>
        /// <returns></returns>
        public Task<List<RedeemCodeDetail>> GetList(long mallID, long userID, RedeemCodeStatus? redeemCodeStatu, long? redeemCodeID,
            DateTime? startexpireTime, DateTime? endexpireTime,
            DateTime? startenableTime, DateTime? endenableTime,
            DateTime? startredeemTime, DateTime? endredeemTime,
            List<long> skuIDList, string redeemCode, long autoSkuID,
            int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, userID, redeemCodeStatu, redeemCodeID, startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID);

            SortDefinition<RedeemCodeDetail> sort = null;
            sort = Sort.Descending(t => t.ID);

            int limit = pageSize;

            int skip = (pageIndex - 1) * pageSize;

            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        /// <summary>
        /// 获取兑换码生成记录总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="enableTime"></param>
        /// <returns></returns>
        public Task<long> GetCount(long mallID, long userID, RedeemCodeStatus? redeemCodeStatu, long? redeemCodeID,
            DateTime? startexpireTime, DateTime? endexpireTime,
            DateTime? startenableTime, DateTime? endenableTime,
            DateTime? startredeemTime, DateTime? endredeemTime,
            List<long> skuIDList, string redeemCode, long autoSkuID)
        {
            var filter = GetListFilter(mallID, userID, redeemCodeStatu, redeemCodeID, startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID);
            return CountAsync(filter);
        }

        /// <summary>
        /// 导出兑换码数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCodeID"></param>
        /// <returns></returns>
        public Task<long> GetExportCount(long mallID, long redeemCodeID)
        {
            return CountAsync(A => A.MallID == mallID && A.RedeemCodeID == redeemCodeID);
        }

        /// <summary>
        /// 导出兑换码列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCodeID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Task<List<RedeemCodeDetail>> GetExportList(long mallID, long redeemCodeID, int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<RedeemCodeDetail>>();

            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.RedeemCodeID, redeemCodeID));

            var filter = Filter.And(filterList);

            SortDefinition<RedeemCodeDetail> sort = null;
            sort = Sort.Descending(t => t.ID);

            int limit = pageSize;

            int skip = (pageIndex - 1) * pageSize;

            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        /// <summary>
        /// 过滤条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="enableTime"></param>
        /// <returns></returns>
        FilterDefinition<RedeemCodeDetail> GetListFilter(long mallID, long userID, RedeemCodeStatus? redeemCodeStatu, long? redeemCodeID,
            DateTime? startexpireTime, DateTime? endexpireTime,
            DateTime? startenableTime, DateTime? endenableTime,
            DateTime? startredeemTime, DateTime? endredeemTime,
            List<long> skuIDList, string redeemCode, long autoSkuID)
        {
            var filterList = new List<FilterDefinition<RedeemCodeDetail>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            //if (!string.IsNullOrEmpty(keyword))
            //{
            //    filterList.Add(Filter.Or(Filter.Eq(x => x.CardNo, keyword), Filter.Eq(x => x.Mobile, keyword)));
            //}
            if (userID > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID));
            }

            if (redeemCodeID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.RedeemCodeID, redeemCodeID.Value));
            }

            if (redeemCodeStatu.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.RedeemCodeStatus, redeemCodeStatu.Value));
            }

            #region 生成时间过滤

            if (startenableTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.EnableTime, startenableTime.Value));
            }
            if (endenableTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.EnableTime, endenableTime.Value));
            }

            #endregion

            #region 过期时间过滤

            if (startexpireTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ExpireTime, startexpireTime.Value));
            }
            if (endexpireTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ExpireTime, endexpireTime.Value));
            }

            #endregion

            #region 兑换时间过滤

            if (startredeemTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.RedeemTime, startredeemTime.Value));
            }
            if (endredeemTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.RedeemTime, endredeemTime.Value));
            }

            #endregion

            //注：因为卡级、规格是两个不同的筛选条件，考虑到如果两个条件都有值时，查询的数据就要同时满足两个条件
            if (skuIDList != null && skuIDList.Count > 0)
            {
                filterList.Add(Filter.Where(x => skuIDList.Contains(x.SkuID)));
            }
            if (autoSkuID > 0 || autoSkuID == -1)
            {
                filterList.Add(Filter.Where(x => x.SkuID == autoSkuID));
            }

            if (!string.IsNullOrWhiteSpace(redeemCode))
            {
                filterList.Add(Filter.Where(x => x.RedeemCode == redeemCode));
            }

            return Filter.And(filterList);
        }
    }
}
