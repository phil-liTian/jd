using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository
{
    /// <summary>
    /// 导出任务
    /// </summary>
    public class OrderExportTaskRepo : BaseRepository<OrderExportTask, string>
    {
        public OrderExportTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取某商场ID，返回指定时间内特定状态的列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="exportStatus"></param>
        /// <param name="date"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OrderExportTask>> GetExportList(long mallID, ExportStatus? exportStatus, DateTime? date, int pageIndex = 0, int pageSize = 10)
        {
            var filter = GetFilter(mallID, exportStatus, date: date);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 导出列表集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="exportStatus"></param>
        /// <param name="customName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.OrderExportTask>> GetList(long? mallID, ExportStatus? exportStatus, string customName = null, string author = null, int pageIndex = 0, int pageSize = 10)
        {
            var filter = GetFilter(mallID, exportStatus, customName, author);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 导出列表总数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="exportStatus"></param>
        /// <param name="customName"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, ExportStatus? exportStatus, string customName = null, string author = null)
        {
            var filter = GetFilter(mallID, exportStatus, customName, author);
            long count = await CountAsync(filter);
            return count;
        }

        public async Task<Mc.Park.Entity.OrderExportTask> getOrderExportTask(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            return await GetAsync(filter);
        }

        public FilterDefinition<Mc.Park.Entity.OrderExportTask> GetFilter(long? mallID, ExportStatus? exportStatus, string customName = null, string author = null, DateTime? date = null)
        {
            List<FilterDefinition<Entity.OrderExportTask>> filterList = new List<FilterDefinition<Mc.Park.Entity.OrderExportTask>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID.Value));
            }
            if (exportStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ExportStatus == exportStatus));
            }
            if (!string.IsNullOrWhiteSpace(customName))
            {
                filterList.Add(Filter.Where(x => x.CustomName == customName));
            }
            if (date.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= date.Value));
            }
            if (!string.IsNullOrWhiteSpace(author))
            {
                filterList.Add(Filter.Where(x => x.Author == author));
            }

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
