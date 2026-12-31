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
    public class APPAdvertisementRepo : MallBase_OPLog_Repository_Mongo<APPAdvertisement, long>
    {
        /// <summary>
        /// 获取AppInfo配置信息
        /// </summary>
        /// <param name="projectAppID">App配置关联Id</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<APPAdvertisement>> GetList(long? mallid, List<long> projectappidlist, string advertisementname, DateTime? starttime, DateTime? endtime, Status? status,int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, projectappidlist, advertisementname, starttime, endtime, status);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取列表 Count
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallid, List<long> projectappidlist, string advertisementname, DateTime? starttime, DateTime? endtime, Status? status, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, projectappidlist, advertisementname, starttime, endtime, status);
            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<APPAdvertisement> GetFilter(long? mallid, List<long> projectappidlist, string advertisementname, DateTime? starttime, DateTime? endtime, Status? status)
        {
            List<FilterDefinition<APPAdvertisement>> filterList = new List<FilterDefinition<APPAdvertisement>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            else
            {
                filterList.Add(Filter.Gt(x => x.ProjectAppID, 0));
            }
            if (projectappidlist!=null)
            {
                filterList.Add(Filter.Where(x=> projectappidlist.Contains(x.ProjectAppID)));
            }
            if (!string.IsNullOrEmpty(advertisementname))
            {
                filterList.Add(Filter.Eq(x => x.AdvertisementName, advertisementname));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            if (starttime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.StartTime, starttime.Value));
            }
            if (endtime.HasValue)
            {
                var endtimes = endtime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.EndTime, endtimes));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
