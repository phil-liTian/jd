using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mc.Mall.Entity;

namespace Mc.Mall.MP.Repository
{
    public class MallQAFastReplyRepo : MallBase_OPLog_Repository_Mongo<MallQAFastReply, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MallQAFastReply>> GetList(long? mallId, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallId);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 总数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId)
        {
            var filter = GetFilter(mallId);
            var count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<MallQAFastReply> GetFilter(long? mallId)
        {
            List<FilterDefinition<MallQAFastReply>> filterList = new List<FilterDefinition<MallQAFastReply>>();

            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            filterList.Add(Filter.Eq(x => x.IsDel, false));
            filterList.Add(Filter.Eq(x => x.Status, 1));
            var filter = Filter.And(filterList);
            return filter;
        }        
    }
}
