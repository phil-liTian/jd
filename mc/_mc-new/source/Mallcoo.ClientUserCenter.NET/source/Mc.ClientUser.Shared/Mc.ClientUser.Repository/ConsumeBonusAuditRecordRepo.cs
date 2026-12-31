using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.Mongo;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class ConsumeBonusAuditRecordRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsumeBonusAuditRecord, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ConsumeBonusAuditRecord>> GetList(long? mallId = null, long? taskID = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, taskID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId = null, long? taskID = null)
        {
            var filter = GetFilter(mallId, taskID);
            var list = await CountAsync(filter);
            return list;
        }
        /// <summary>
        /// 导出列表查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskID"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<ConsumeBonusAuditRecord>> GetListExport(long? mallId = null, long? taskID = null, int pageSize = 2000, long? id = null)
        {
            FilterDefinition<ConsumeBonusAuditRecord> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallId, taskID, id.Value);
            }
            else
            {
                filter = GetFilter(mallId, taskID, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public FilterDefinition<ConsumeBonusAuditRecord> GetFilter(long? mallId = null, long? taskID = null, long? id = null)
        {
            List<FilterDefinition<ConsumeBonusAuditRecord>> filterList = new List<FilterDefinition<ConsumeBonusAuditRecord>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (taskID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.TaskID, taskID.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(t => t.ID, id.Value));
            }
            filterList.Add(Filter.Eq(t => t.AuditStatus, Enum.ConsumeBonusAuditStatus.Audited));
            filterList.Add(Filter.Eq(t => t.Status, Mall.Enum.Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
