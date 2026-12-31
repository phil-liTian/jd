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
    public class WeixinDefaultReplyInfoRepo : MallBase_OPLog_Repository_Mongo<WeixinDefaultReplyInfo, long>
    {
        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<WeixinDefaultReplyInfo>> GetList(long mallID, DateTime? startTime, DateTime? endTime, Status? status, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, startTime, endTime, status, key);

            SortDefinition<WeixinDefaultReplyInfo> sort = null;
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        public Task<long> GetCount(long mallID, DateTime? startTime, DateTime? endTime, Status? status, string key)
        {
            var filter = GetListFilter(mallID, startTime, endTime, status, key);
            return CountAsync(filter);
        }

        private FilterDefinition<WeixinDefaultReplyInfo> GetListFilter(long mallID, DateTime? startTime, DateTime? endTime, Status? status, string key)
        {
            List<FilterDefinition<WeixinDefaultReplyInfo>> filterList = new List<FilterDefinition<WeixinDefaultReplyInfo>>();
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
                filterList.Add(Filter.Where(x => x.DefaultReply.Contains(key)));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        public Task<WeixinDefaultReplyInfo> GetDefaultReplyByMallID(long mallID)
        {
            return GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);
        }
    }
}
