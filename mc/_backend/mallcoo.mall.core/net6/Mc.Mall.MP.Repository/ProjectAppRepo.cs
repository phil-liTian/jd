using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ProjectAppRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.ProjectApp, long>
    {
        /// <summary>
        /// 获取App配置信息
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ProjectApp>> GetList(long? mallID, string name = "", int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, name);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取列表 Count
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, string name = "")
        {
            var filter = GetFilter(mallID, name);
            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<Mc.Mall.Entity.ProjectApp> GetFilter(long? mallID, string name = "")
        {
            List<FilterDefinition<Mc.Mall.Entity.ProjectApp>> filterList = new List<FilterDefinition<Mc.Mall.Entity.ProjectApp>>();
            if (!String.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(name)));
            }
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallIDs.Contains(mallID.Value)));
            }
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ProjectApp>> GetList(List<long> mallids)
        {
            List<FilterDefinition<Mc.Mall.Entity.ProjectApp>> filterList = new List<FilterDefinition<Mc.Mall.Entity.ProjectApp>>();
            filterList.Add(Filter.AnyIn(x => x.MallIDs, mallids));
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter);
            return list;
        }
    }
}
