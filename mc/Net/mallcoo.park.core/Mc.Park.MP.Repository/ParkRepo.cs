using Mallcoo.BzLog.AOP;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.Park, long>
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
        public async Task<List<Entity.Park>> GetList(long mallId, DateTime? startTime, DateTime? endTime, Status? status, string key, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, status, key);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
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
        public FilterDefinition<Mc.Park.Entity.Park> GetFilter(long mallId, DateTime? startTime, DateTime? endTime, Status? status, string key)
        {
            List<FilterDefinition<Entity.Park>> filterList = new List<FilterDefinition<Mc.Park.Entity.Park>>();
            
            filterList.Add(Filter.Where(x => x.MallID == mallId));
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Where(x => x.Status == status.Value));
            }
            if (!string.IsNullOrEmpty(key))
            {
                filterList.Add(Filter.Where(x => x.ParkName.Contains(key) || x.Address.Contains(key)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        ///ID是否存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<bool> IsExsitsParkID(long mallID, int ParkID)
        {
            return await ExistsAsync(x => x.MallID == mallID && x.ParkID == ParkID);
        }

        public async Task<bool> IsExsitsParkCode(long mallID, string ParkCode)
        {
            return await ExistsAsync(x => x.MallID == mallID && x.ParkCode == ParkCode);
        }

        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.Park")]
        public async Task UpdateAsync(long id, Mc.Park.Entity.Park entity, BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }

        /// <summary>
        /// 商场下是否存在该车场
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<bool> IsExsitsPark(long mallID, long ParkID)
        {
            return await ExistsAsync(x => x.MallID == mallID && x.ID == ParkID);
        }

        /// <summary>
        /// 获取车场
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Entity.Park> GetParkModel(long mallID)
        {
            return await GetAsync(filterExp: x => x.MallID == mallID && x.Status == Status.Normal, sortExp: x => x.CreateTime);
        }
    }
}
