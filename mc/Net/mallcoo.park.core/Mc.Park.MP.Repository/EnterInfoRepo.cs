using Mc.Park.BaseRepository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Mc.Park.MP.Repository
{
    public class EnterInfoRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.EnterInfo, string>
    {
        /// <summary>
        /// 获取入场记录列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.EnterInfo>> GetList(long mallId, DateTime? startTime, DateTime? endTime, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, key);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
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
        public async Task<long> GetCount(long mallId, DateTime? startTime, DateTime? endTime, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, key);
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
        public FilterDefinition<Mc.Park.Entity.EnterInfo> GetFilter(long mallId, DateTime? startTime, DateTime? endTime, string key)
        {
            List<FilterDefinition<Entity.EnterInfo>> filterList = new List<FilterDefinition<Mc.Park.Entity.EnterInfo>>();
            
            filterList.Add(Filter.Where(x => x.MallID == mallId));
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.InTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.InTime <= (endTime.Value.AddDays(1))));
            }
            if (!string.IsNullOrEmpty(key))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == key ));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
