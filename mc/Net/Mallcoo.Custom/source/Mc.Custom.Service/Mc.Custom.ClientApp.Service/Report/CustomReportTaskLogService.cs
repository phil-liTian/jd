using Mc.Custom.ClientApp.Repository.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 定制报表日志
    /// </summary>
    public class CustomReportTaskLogService
    {
        Lazy<CustomReportTaskLogRepo> CustomReportTaskLogRepo = new Lazy<CustomReportTaskLogRepo>();
        public async Task LogError(long mallId, string mallName, string business, string message, string description = "", DateTime? time = null)
        {
            await CustomReportTaskLogRepo.Value.InsertAsync(new Entity.Report.CustomReportTaskLog()
            {
                MallID = mallId,
                MallName = mallName,
                Business = business,
                Description = description,
                Message = message,
                Type = 0,
                Time = time.HasValue ? time.Value : DateTime.Now,
            });
        }
        public async Task LogInfo(long mallId, string mallName = "", string business = "", string message = "", string description = "", DateTime? time = null)
        {
            await CustomReportTaskLogRepo.Value.InsertAsync(new Entity.Report.CustomReportTaskLog()
            {
                MallID = mallId,
                MallName = mallName,
                Business = business,
                Description = description,
                Message = message,
                Type = 1,
                Time = time.HasValue ? time.Value : DateTime.Now,
            });
        }

        public async Task LogException(long mallId, string mallName, string business, Exception ex, string message = "", DateTime? time = null)
        {
            await CustomReportTaskLogRepo.Value.InsertAsync(new Entity.Report.CustomReportTaskLog()
            {
                MallID = mallId,
                MallName = mallName,
                Business = business,
                Description = ex.StackTrace,
                Message = $"{message} | {ex.Message}",
                Type = -1,
                Time = time.HasValue ? time.Value : DateTime.Now,
            });
        }

        public async Task Delete(long idStart, long idEnd = 0)
        {
            if (idEnd == 0)
            {
                idEnd = idStart;
            }
            await CustomReportTaskLogRepo.Value.DeleteManyAsync(o => o.ID >= idStart && o.ID <= idEnd);
        }
    }
}
