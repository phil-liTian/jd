using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 订单导出任务
    /// </summary>
    public class OrderExportTaskRepo : BaseRepository<OrderExportTask, string>
    {
        public OrderExportTaskRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<OrderExportTask>> GetList(long mallID, string business, ExportStatus status = ExportStatus.NotExport, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, business, status);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallID, string business, ExportStatus status = ExportStatus.NotExport)
        {
            var filter = GetFilter(mallID, business, status);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<OrderExportTask> GetFilter(long mallID, string busniess, ExportStatus status = ExportStatus.NotExport)
        {
            List<FilterDefinition<OrderExportTask>> filterList = new List<FilterDefinition<OrderExportTask>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            if (!string.IsNullOrWhiteSpace(busniess))
            {
                filterList.Add(Filter.Where(x => x.BusinessName == busniess));
            }
            if (status != ExportStatus.NotExport)
            {
                filterList.Add(Filter.Where(x => x.ExportStatus == status));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }

    public class OrderExportTaskLogRepo : BaseRepository<OrderExportTaskLog, string>
    {
        public OrderExportTaskLogRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
    }
}
