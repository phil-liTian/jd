
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.ClientUser.Enum;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using Mc.ClientUser.Code;
using Mc.ClientUser.EBService;
using Mc.ClientUser.Service.ContractModel;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Service.TaskService.EventBusTask
{
    public class EventBusTaskService
    {

        #region 仓储
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        #endregion

        public static int Max = 200;
        public static System.Collections.Concurrent.ConcurrentDictionary<int, Task> TaskPoll = new System.Collections.Concurrent.ConcurrentDictionary<int, Task>();
        /// <summary>
        /// 事件处理服务
        /// </summary>
        /// <returns></returns>
        public static async Task EventBusTaskJob(List<int> businessType, int intervalSecond)
        {
            try
            {
                if (businessType == null || businessType.Count == 0)
                {
                    return;
                }
                if (TaskPoll.Count() < Max)
                {
                    //var malidlist = new List<long>() { 10620, 10618, 10596 };
                    var ebTask = await eventBusTaskRepo.FindOneAndUpdateAsync(t => (t.ProcessState == Enum.ProcessState.NotProcess || t.ProcessState == Enum.ProcessState.Processing) && t.RunTime <= DateTime.Now && t.CreateTime < DateTime.Now.AddSeconds(-2) && t.RunNumber < 3 && businessType.Contains(t.BusinessType), EventBusTaskRepo.Update.Set(t => t.RunTime, (DateTime.Now.AddSeconds(intervalSecond))).Inc(t => t.RunNumber, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.ProcessState, Enum.ProcessState.Processing), sortExp: t => t.CreateTime, sortType: SortType.Ascending);

                    if (ebTask == null)
                    {
                        // 当前未查询到任务，则间隔1秒后继续（去除）
                        // System.Threading.Thread.Sleep(1000);
                        return;
                    }
                    StartOne(ebTask);
                }
            }
            catch (Exception ex)
            {
                Util.Loger.GetInstance.LogInfo("EventBusTaskJob 服务异常：" + ex.Message);
            }
        }
        public static bool StartOne(Entity.Task.EventBusTask ebTask)
        {
            var task = CreateTask(ebTask);
            TaskPoll.TryAdd(task.Id, task);
            //Loger.GetInstance.LogInfo(string.Format("并行任务数量{0}", TaskPoll.Count()));
            task.Start();
            return true;
        }
        private static Task CreateTask(Entity.Task.EventBusTask ebTask)
        {
            var task = new Task(async () =>
            {
                try
                {
                    var response = new ResponseModel();
                    var eventBusTaskLog = new Entity.Task.EventBusTaskLog();
                    eventBusTaskLog.MallID = ebTask.MallID;
                    eventBusTaskLog.BusinessType = ebTask.BusinessType;
                    eventBusTaskLog.RefID = ebTask.RefID.ToString();
                    eventBusTaskLog.ExternalRefID = ebTask.ExternalRefID;
                    eventBusTaskLog.EventBusTaskID = ebTask.ID;
                    eventBusTaskLog.RunNumber = ebTask.RunNumber;
                    eventBusTaskLog.ExecuteBeforeTime = DateTime.Now;
                    eventBusTaskLog.IsSucess = true;

                    switch (ebTask.BusinessType)
                    {
                        case 1:
                           response= await ConsumeBonusCallBackManager.Exec(ebTask);
                            break;
                        case 2:
                            response = await EBService.UpdateBonusCallBackTacticCenter.UpdateBonusCallBackManager.Exec(ebTask);
                            break;
                        case 3:
                            response = await RegisterPUserCallBackManager.Exec(ebTask);
                            break;
                        case 4:
                            response = await EBService.ReceiptDiscernTacticCenter.ReceiptDiscernManager.Exec(ebTask);
                            break;
                        case 5:
                            response = await EBService.ReceiptDiscernBackTacticCenter.ReceiptDiscernBackManager.Exec(ebTask);
                            break;
                        case 10:
                            System.Threading.Thread.Sleep(100);
                            await eventBusTaskRepo.FindOneAndDeleteAsync(t => t.ID == ebTask.ID);
                            break;
                        default:
                            break;
                    }

                    if (response.Code == CodeEnum.Success.GetValue())
                    {
                        await eventBusTaskRepo.DeleteOneAsync(t => t.ID == ebTask.ID);

                        eventBusTaskLog.IsSucess = true;
                        eventBusTaskLog.BackCallErrMessage = response.Message;
                    }
                    else
                    {
                        eventBusTaskLog.IsSucess = false;
                        eventBusTaskLog.Code = response.Code.ToString();
                        eventBusTaskLog.ErrMessage = response.Message;
                        //1.任务类型为消费积分或者加积分，并且异常为积分超上限时不执行重试操作直接失败
                        //2.执行次数大于等于2
                        if (((ebTask.BusinessType == 1 || ebTask.BusinessType == 2) && response.Code == Code.BonusCodeEnum.AboveLimit.GetValue())
                            || ebTask.RunNumber >= 2)
                        {
                            // 结束状态返回给TSP相当于成功
                            response.Code = CodeEnum.Success.GetValue();
                            await eventBusTaskRepo.DequeueFailedAsync(ebTask.ID, response.Message);
                        }
                        else
                        {
                            await eventBusTaskRepo.UnDequeueAsync(ebTask.ID);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Util.Loger.GetInstance.LogInfo("CreateTask 服务异常：" + ex.Message);
                }
            });
            task.ContinueWith(t =>
            {
                Task taskvalue = null;
                if (!TaskPoll.TryRemove(t.Id, out taskvalue))
                {
                    taskvalue.Dispose();
                    taskvalue = null;
                    GC.Collect();
                    //Loger.GetInstance.LogInfo(string.Format("移除任务失败{0}", t.Id));
                }
            });
            return task;
        }
    }
}
