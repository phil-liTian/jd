using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ProjectConfigRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.ProjectConfig, long>
    {
        /// <summary>
        /// 获取App配置信息
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ProjectConfig>> GetList(long? mallID,string name = "", int pageIndex = 1, int pageSize = 0)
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

        private FilterDefinition<Mc.Mall.Entity.ProjectConfig> GetFilter(long? mallID, string name = "")
        {
            List<FilterDefinition<Mc.Mall.Entity.ProjectConfig>> filterList = new List<FilterDefinition<Mc.Mall.Entity.ProjectConfig>>();
            if (!String.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(name)));
            }
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IDList.Contains(mallID.Value)));

            }
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            var filter = Filter.And(filterList);
            return filter;
        }


    }
}
