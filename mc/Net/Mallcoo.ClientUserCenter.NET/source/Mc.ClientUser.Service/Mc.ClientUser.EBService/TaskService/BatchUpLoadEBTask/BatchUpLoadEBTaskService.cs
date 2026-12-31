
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
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Service.TaskService.BatchUpLoadEBTask
{
    public class BatchUpLoadEBTaskService
    {

        #region 仓储

        private static BatchUpLoadTaskRepo batchUpLoadTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchUpLoadTaskRepo>();
            }
        }
        private static BatchUpLoadTaskLogRepo batchUpLoadTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BatchUpLoadTaskLogRepo>();
            }
        }
        #endregion

        public static int Max = 200;
        public static System.Collections.Concurrent.ConcurrentDictionary<int, Task> TaskPoll = new System.Collections.Concurrent.ConcurrentDictionary<int, Task>();
        /// <summary>
        /// 事件处理服务
        /// </summary>
        /// <returns></returns>
        public static async Task BatchUpLoadEBTaskJob(List<int> businessType, int intervalSecond)
        {
            try
            {
                //DateTime curTime = DateTime.Now;
                //DateTime handleMaxTime = curTime.Date.AddHours(6);
                ////批量任务只支持晚上12点后，第二天早上6点之前操作。
                //if (curTime >= handleMaxTime)
                //{
                //    return;
                //}

                if (businessType == null || businessType.Count == 0)
                {
                    return;
                }
                if (TaskPoll.Count() < Max)
                {
                    foreach (var busType in businessType)
                    {
                        //存在正在处理中的Task的相同的MallID、BusinessType的任务不执行
                        List<long> mallIDList = new List<long>();
                        var processingTaskList = await batchUpLoadTaskRepo.GetListAsync(t => t.BusinessType == busType && t.ProcessState == BatchUploadProcessState.Processing);
                        if (processingTaskList?.Count > 0)
                        {
                            mallIDList = processingTaskList.Select(t => t.MallID).ToList();
                        }

                        //var ebTask = await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => (t.ProcessState == Enum.BatchUploadProcessState.LineUp) && t.RunTime <= DateTime.Now && t.CreateTime < DateTime.Now.AddSeconds(-2) && t.RunNumber < 3 && businessType.Contains(t.BusinessType), BatchUpLoadTaskRepo.Update.Set(t => t.RunTime, (DateTime.Now.AddSeconds(intervalSecond))).Inc(t => t.RunNumber, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.ProcessState, Enum.BatchUploadProcessState.Processing), sortExp: t => t.CreateTime, sortType: MongoDB.Repository.SortType.Ascending);
                        var ebTask = await batchUpLoadTaskRepo.FindOneAndUpdateAsync(t => (t.ProcessState == Enum.BatchUploadProcessState.LineUp) && !mallIDList.Contains(t.MallID) && t.CreateTime < DateTime.Now.AddSeconds(-2) && t.BusinessType == busType, BatchUpLoadTaskRepo.Update.Set(t => t.RunTime, (DateTime.Now.AddSeconds(intervalSecond))).Inc(t => t.RunNumber, 1).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "系统").Set(t => t.ProcessState, Enum.BatchUploadProcessState.Processing), sortExp: t => t.CreateTime, sortType: SortType.Ascending);

                        if (ebTask == null)
                        {
                            continue;
                            //return;
                        }

                        ///写入状态为开始处理状态的任务Log
                        await batchUpLoadTaskLogRepo.InsertAsync(new Entity.Task.BatchUploadTaskLog()
                        {
                            MallID = ebTask.MallID,
                            RefID = ebTask.ID,
                            BusinessType = ebTask.BusinessType,
                            HandleType = BatchUploadHandleType.Processing,
                            ExecuteBeforeTime = DateTime.Now,
                            ExecuteAfterTime = DateTime.Now,
                            Creator = "系统",
                            Updator = "系统",
                            IsSucess = true,
                            Code = "1"
                        });

                        StartOne(ebTask);
                    }
                }
            }
            catch (Exception ex)
            {
                Util.Loger.GetInstance.LogInfo("BatchUpLoadEBTaskJob 服务异常：" + ex.Message);
            }
        }
        public static bool StartOne(Entity.Task.BatchUploadTask ebTask)
        {
            var task = CreateTask(ebTask);
            TaskPoll.TryAdd(task.Id, task);
            //Loger.GetInstance.LogInfo(string.Format("并行任务数量{0}", TaskPoll.Count()));
            task.Start();
            return true;
        }
        private static Task CreateTask(Entity.Task.BatchUploadTask ebTask)
        {
            var task = new Task(async () =>
            {
                try
                {
                    switch (ebTask.BusinessType)
                    {
                        case 1://批量修改会员信息
                            await EBService.BatchUploadUpdateMemberTacticCenter.BatchUploadUpdateMemberManager.Exec(ebTask);
                            break;
                        case 2://批量打标签
                            await EBService.BatchUploadMemberTagTacticCenter.BatchUploadMemberTagManager.Exec(ebTask);
                            break;
                        case 3://批量开卡
                            await EBService.BatchUploadOpenCardTacticCenter.BatchUploadOpenCardManager.Exec(ebTask);
                            break;
                        case 10:
                            System.Threading.Thread.Sleep(100);
                            await batchUpLoadTaskRepo.FindOneAndDeleteAsync(t => t.ID == ebTask.ID);
                            break;
                        default:
                            break;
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
