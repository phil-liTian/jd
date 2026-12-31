using Mc.Park.BaseRepository.Model;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 融断恢复记录
    /// </summary>
    public class InterfaceFuseLogRepo : ExtParkBaseRepository_Mongo<InterfaceFuseLog, string>
    {
        /// <summary>
        /// 获取日志列表
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.InterfaceFuseLog>> GetList(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "", int pageIndex = 0, int pageSize = 10)
        {
            var filter = GetFilter(mallID, startTime, endTime, method, keyword);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取日志列表Count
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "")
        {
            var filter = GetFilter(mallID, startTime, endTime, method, keyword);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.InterfaceFuseLog> GetFilter(long mallID, DateTime? startTime = null, DateTime? endTime = null, string method = "", string keyword = "")
        {
            List<FilterDefinition<Entity.InterfaceFuseLog>> filterList = new List<FilterDefinition<Mc.Park.Entity.InterfaceFuseLog>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID));

            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }

            if (!string.IsNullOrEmpty(method))
            {
                filterList.Add(Filter.Where(x => x.MethodName.Equals(method)));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                //filterList.Add(Filter.Where(x => x.Keyword.Contains(keyword)));
            }
            filterList.Add(Filter.Where(x => x.FuseType == 0));

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task RecoveryAsync(string id, string updator)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, x => x.Set(f => f.IsRecovery, true).Set(f => f.RecoverState, 2)
            .Set(f => f.UpdateTime, DateTime.Now)
            .Set(f => f.Updator, updator));
        }
    }
}
