using Mc.ClientUser.EBService.UpdateBonusCallBackTacticCenter;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.HF.ContractModels;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.BatchBonusService.HostApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DequeueController : ControllerBase
    {
        private static BatchBonusTaskRepo batchBonusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchBonusTaskRepo>();
            }
        }

        private static EventBusTaskLogRepo eventBusTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskLogRepo>();
            }
        }

        [HttpPost]
        public async Task<JobResponse<string>> Post(JobRequest<long> request)
        {
            var res = new JobResponse<string>();
            //var result = string.Empty;
            //var bt = await batchBonusTaskRepo.GetAsync(t => t.ID == request.Data);
            //if (bt != null)
            //{
            //    result = await UpdateBonusCallBackManager.Exec(bt);
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        res.Code = -1;
            //        res.Message = result;
            //    }
            //}
            //return res;
            var result = string.Empty;
            var bt = await batchBonusTaskRepo.GetAsync(t => t.ID == request.Data);
            if (bt == null)
            {
                return res;
            }

            var eventBusTaskLog = new Entity.Task.EventBusTaskLog();
            eventBusTaskLog.MallID = bt.MallID;
            eventBusTaskLog.BusinessType = bt.BusinessType;
            eventBusTaskLog.RefID = bt.RefID.ToString();
            eventBusTaskLog.ExternalRefID = bt.ExternalRefID;
            eventBusTaskLog.EventBusTaskID = bt.ID;
            eventBusTaskLog.RunNumber = bt.RunNumber;
            eventBusTaskLog.ExecuteBeforeTime = DateTime.Now;
            eventBusTaskLog.IsSucess = true;

            try
            {
                var ebTask = ModelConverter.ConvertObject<Mc.ClientUser.Entity.Task.BatchBonusTask, Mc.ClientUser.Entity.Task.EventBusTask>(bt);
                var response = await UpdateBonusCallBackManager.Exec(ebTask);

                if (response.Code == CodeEnum.Success.GetValue())
                {
                    await batchBonusTaskRepo.DeleteOneAsync(t => t.ID == bt.ID);

                    eventBusTaskLog.IsSucess = true;
                    eventBusTaskLog.BackCallErrMessage = response.Message;
                }
                else
                {
                    eventBusTaskLog.IsSucess = false;
                    eventBusTaskLog.Code = response.Code.ToString();
                    eventBusTaskLog.ErrMessage = response.Message;

                    res.Code = response.Code;
                    res.Message = response.Message;

                    await batchBonusTaskRepo.FindOneAndUpdateAsync(t => t.ID == bt.ID,
                        BatchBonusTaskRepo.Update.Set(t => t.ProcessState, ProcessState.Fail)
                        .Set(t => t.ErrMessage, eventBusTaskLog.ErrMessage)
                        .Set(t => t.UpdateTime, DateTime.Now)
                        .Inc(t => t.RunNumber, 1));
                }

            }
            catch (Exception ex)
            {
                eventBusTaskLog.IsSucess = false;
                eventBusTaskLog.Code = "-1";
                eventBusTaskLog.ErrMessage = "系统异常：" + ex.Message;

                res.Code = -1;
                res.Message = eventBusTaskLog.ErrMessage;

            }

            eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
            await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);

            return res;
        }
    }
}
