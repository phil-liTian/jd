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
    public class AppVersionRepo : MallBase_PPLog_Repository_Mongo<Mc.Mall.Entity.AppVersion_SP, long>
    {
        /// <summary>
        /// 获取App配置信息
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<AppVersion_SP>> GetList(DataSource? appDataSource, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(appDataSource);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取列表 Count
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCount(DataSource? appDataSource)
        {
            var filter = GetFilter(appDataSource);
            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<Mc.Mall.Entity.AppVersion_SP> GetFilter(DataSource? appDataSource)
        {
            List<FilterDefinition<Mc.Mall.Entity.AppVersion_SP>> filterList = new List<FilterDefinition<Mc.Mall.Entity.AppVersion_SP>>();
            if (appDataSource.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.AppDataSource, appDataSource.Value));

            }
            filterList.Add(Filter.Ne(x => x.Status, Enum.Status.Deleted));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
