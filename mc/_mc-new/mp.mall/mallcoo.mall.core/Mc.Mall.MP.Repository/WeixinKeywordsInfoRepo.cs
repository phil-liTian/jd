using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class WeixinKeywordsInfoRepo : MallBase_OPLog_Repository_Mongo<WeixinKeywordsInfo, long>
    {
        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<WeixinKeywordsInfo>> GetList(long mallID, DateTime? startTime, DateTime? endTime, Status? status, string key, int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<WeixinKeywordsInfo>> filterList = new List<FilterDefinition<WeixinKeywordsInfo>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, endTime.Value));
            }
            if (!string.IsNullOrEmpty(key))
            {
                filterList.Add(Filter.Eq(x => x.Keywords, key));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            var filter = Filter.And(filterList);

            SortDefinition<WeixinKeywordsInfo> sort = null;
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        public Task<long> GetCount(long mallID, DateTime? startTime, DateTime? endTime, Status? status, string key)
        {
            List<FilterDefinition<WeixinKeywordsInfo>> filterList = new List<FilterDefinition<WeixinKeywordsInfo>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, endTime.Value));
            }
            if (!string.IsNullOrEmpty(key))
            {
                filterList.Add(Filter.Eq(x => x.Keywords, key));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            var filter = Filter.And(filterList);

            return CountAsync(filter);
        }
    }
}
