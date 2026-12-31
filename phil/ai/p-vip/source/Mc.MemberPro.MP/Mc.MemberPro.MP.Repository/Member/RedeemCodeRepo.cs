using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Mc.MemberPro.MP.Repository
{
    public class RedeemCodeRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCode, long>
    {
        /// <summary>
        /// 获取兑换码生成记录列表
        /// </summary>
        /// <returns></returns>
        public Task<List<RedeemCode>> GetList(long mallID, string keyword, DateTime? startenableTime, DateTime? endenableTime
            , List<long> skuIDList, long skuID, long autoSkuID,
            int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, keyword, startenableTime, endenableTime, skuIDList, skuID, autoSkuID);

            SortDefinition<RedeemCode> sort = null;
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
        public Task<long> GetCount(long mallID, string keyword, DateTime? startenableTime, DateTime? endenableTime, List<long> skuIDList, long skuID, long autoSkuID)
        {
            var filter = GetListFilter(mallID, keyword, startenableTime, endenableTime, skuIDList, skuID, autoSkuID);
            return CountAsync(filter);
        }

        /// <summary>
        /// 过滤条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="enableTime"></param>
        /// <returns></returns>
        FilterDefinition<RedeemCode> GetListFilter(long mallID, string keyword, DateTime? startenableTime, DateTime? endenableTime
            , List<long> skuIDList, long skuID, long autoSkuID)
        {
            var filterList = new List<FilterDefinition<RedeemCode>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (!string.IsNullOrEmpty(keyword))
            {
                int ID = 0;

                int.TryParse(keyword, out ID);

                filterList.Add(Filter.Or(Filter.Eq(x => x.Title, keyword), Filter.Eq(x => x.ID, ID), Filter.Eq(x => x.Releaser, keyword)));
            }

            if (startenableTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.EnableTime, startenableTime.Value));
            }
            if (endenableTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.EnableTime, endenableTime.Value));
            }

            //注：因为卡级、规格ID、规格名称是三个不同的筛选条件，考虑到如果三个条件都有值时，查询的数据就要同时满足三个条件
            if (skuIDList != null && skuIDList.Count > 0)
            {
                filterList.Add(Filter.Where(x => skuIDList.Contains(x.SkuID)));
            }
            if (skuID > 0)
            {
                filterList.Add(Filter.Where(x => x.SkuID == skuID));
            }
            if (autoSkuID > 0 || autoSkuID == -1)
            {
                filterList.Add(Filter.Where(x => x.SkuID == autoSkuID));
            }

            return Filter.And(filterList);
        }

    }
}
