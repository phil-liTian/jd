using Mc.Custom.ClientApp.Repository.Logs;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Logs
{
    /// <summary>
    /// BI事件数据导入日志
    /// </summary>
    public class BIEventImportLogService
    {
        BIEventImportLogRepo logRepo => RepositoryContainer.Resolve<BIEventImportLogRepo>();

        public async Task LogAsync<T>(long mallId, T eventData, McOpenAPI.McOpenAPI10ContractModel.BIEventResponse response, string mallName = null) where T : McOpenAPI.McOpenAPI10ContractModel.BIEventData
        {
            var logData = new Entity.Logs.BIEventImportLog()
            {
                MallID = mallId,
                Code = response.Code,
                Message = response.Message,
                TraceID = response.Data.TraceID,
                unique_id = eventData.unique_id,
                Time = eventData.time,
                EventType = eventData.GetEventType().ToString(),
                EventData = Newtonsoft.Json.JsonConvert.SerializeObject(eventData),
                MallName = mallName,
                CreateTime = DateTime.Now,
            };
            await logRepo.InsertAsync(logData);
        }
    }
}
