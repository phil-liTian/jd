using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class WeixinArticleTemplateRepo : MallBase_OPLog_Repository_Mongo<WeixinArticleTemplate, long>
    {
        /// <summary>
        /// 列表页面分页查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<WeixinArticleTemplate>> GetList(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filters = new List<FilterDefinition<WeixinArticleTemplate>>();
            filters.Add(Filter.Eq(x => x.MallID, mallID));
            var filter = Filter.And(filters);

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: null, limit: limit, skip: skip);
        }

        public Task<long> GetCount(long mallID)
        {
            var filters = new List<FilterDefinition<WeixinArticleTemplate>>();
            filters.Add(Filter.Eq(x => x.MallID, mallID));
            var filter = Filter.And(filters);

            return CountAsync(filter);
        }

        public Task<WeixinArticleTemplate> Get(long ID)
        {
            return GetAsync(ID);
        }
    }
}
