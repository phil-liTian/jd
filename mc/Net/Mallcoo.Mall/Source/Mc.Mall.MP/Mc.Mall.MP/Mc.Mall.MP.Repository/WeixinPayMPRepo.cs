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
    public class WeixinPayMpRepo : MallBase_OPLog_Repository_Mongo<WeixinPayMp, long>
    {
        /// <summary>
        /// 支付公众号分页查询
        /// </summary>
        /// <param name="Status">状态</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<WeixinPayMp>> GetList(Status? status, string appID,int isAuthorized, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            SortDefinition<WeixinPayMp> sort = Sort.Descending(t => t.UpdateTime);

            var filter = GetListFilter(status, appID, isAuthorized);

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }


        /// <summary>
        /// 支付公众号数量
        /// </summary>
        /// <param name="Status">状态</param>
        /// <returns></returns>
        public Task<long> GetCount(Status? status, string appID, int isAuthorized)
        {
            var filter = GetListFilter(status, appID, isAuthorized);
            return CountAsync(filter);
        }

        private FilterDefinition<WeixinPayMp> GetListFilter(Status? status, string appID, int isAuthorized)
        {
            List<FilterDefinition<WeixinPayMp>> filterList = new List<FilterDefinition<WeixinPayMp>>();
            if (!status.HasValue)
            {
                filterList.Add(Filter.Ne(t => t.Status, Status.Deleted));
            }
            else
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            if (!string.IsNullOrEmpty(appID))
            {
                filterList.Add(Filter.Eq(t => t.AppID, appID));
            }
            filterList.Add(Filter.Eq(t => t.IsAuthorized, isAuthorized));
            var filter = Filter.And(filterList);

            return filter;
        }
    }

}
