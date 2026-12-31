using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkCouponWhiteListRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.ParkCouponWhiteList, long>
    {
        /// <summary>
        /// 获取车场列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkCouponWhiteList>> GetList(long mallId, DateTime? startTime, DateTime? endTime, Status? status, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, status, key);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取车场列表Count
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallId, DateTime? startTime, DateTime? endTime, Status? status, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, status, key);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkCouponWhiteList> GetFilter(long mallId, DateTime? startTime, DateTime? endTime, Status? status, string key)
        {
            List<FilterDefinition<Entity.ParkCouponWhiteList>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkCouponWhiteList>>();
            filterList.Add(Filter.Where(x => x.Status == Status.Normal));
            if (mallId > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallId));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value));
            }
            //if (status.HasValue)
            //{
            //    filterList.Add(Filter.Where(x => x.Status == status.Value));
            //}
            if (!string.IsNullOrEmpty(key))
            {
                filterList.Add(Filter.Where(x => x.RuleIds.Contains(key)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
