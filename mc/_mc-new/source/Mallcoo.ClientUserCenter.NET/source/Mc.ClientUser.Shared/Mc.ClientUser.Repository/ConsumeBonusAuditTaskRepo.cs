using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class ConsumeBonusAuditTaskRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsumeBonusAuditTask, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskName"></param>
        /// <param name="taskStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ConsumeBonusAuditTask>> GetList(long? mallId=null,string taskName="",ConsumeBonusAuditTaskStatus? taskStatus=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId,taskName,taskStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskName"></param>
        /// <param name="taskStatus"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallId = null, string taskName = "", ConsumeBonusAuditTaskStatus? taskStatus = null)
        {
            var filter = GetFilter(mallId, taskName, taskStatus);
            var list = await CountAsync(filter);
            return list;
        }
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="taskName"></param>
        /// <param name="taskStatus"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public FilterDefinition<ConsumeBonusAuditTask> GetFilter(long? mallId = null, string taskName = "", ConsumeBonusAuditTaskStatus? taskStatus = null, long? id = null)
        {
            List<FilterDefinition<ConsumeBonusAuditTask>> filterList = new List<FilterDefinition<ConsumeBonusAuditTask>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (!string.IsNullOrEmpty(taskName))
            {
                taskName.Replace("+", "\\+");
                filterList.Add(Filter.Where(t => t.TaskName.ToLower().Contains(taskName.ToLower())));
            }

            if (taskStatus.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.TaskStatus, taskStatus.Value));
            }

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(t => t.ID, id.Value));
            }

            filterList.Add(Filter.Eq(t => t.Status, Mall.Enum.Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
