using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class AppInfoRepo :  MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.AppInfo, long>
    {
        /// <summary>
        /// 获取AppInfo配置信息
        /// </summary>
        /// <param name="projectAppID">App配置关联Id</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<AppInfo>> GetList(long? id,long? projectAppID, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(id,projectAppID);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取列表 Count
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCount(long? id,long? projectAppID)
        {
            var filter = GetFilter(id,projectAppID);
            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<Mc.Mall.Entity.AppInfo> GetFilter(long? id,long? projectAppID)
        {
            List<FilterDefinition<Mc.Mall.Entity.AppInfo>> filterList = new List<FilterDefinition<Mc.Mall.Entity.AppInfo>>();
            if (id.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, id.Value));
            }
            if (projectAppID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ProjectAppID, projectAppID.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
