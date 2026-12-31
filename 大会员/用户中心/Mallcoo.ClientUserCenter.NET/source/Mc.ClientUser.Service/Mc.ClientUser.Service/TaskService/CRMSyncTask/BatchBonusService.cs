using System;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Bson;
using MongoDB.Driver;
using NLog;

namespace Mc.ClientUser.Service.TaskService.CRMSyncTask
{
    public class BatchBonusService
    {
        private const string _defaultRouteUrl = "/Dequeue";
        
        private readonly string _appID;
        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly BatchBonusTaskRepo batchBonusTaskRepo = RepositoryContainer.Resolve<BatchBonusTaskRepo>();
        private static readonly TaskFailedHistoryRepo taskFailedHistoryRepo = RepositoryContainer.Resolve<TaskFailedHistoryRepo>();

        public BatchBonusService(string appID)
        {
            _appID = appID;
        }

        /// <summary>
        /// 将三月前的失败任务归档到失败历史记录表
        /// </summary>
        /// <param name="limit"></param>
        public async Task<ResponseModel> ArchivingAsync(int batchLimit = 1000)
        {
            var response = new ResponseModel();
            var list = await batchBonusTaskRepo.GetListAsync(t => t.ProcessState == ProcessState.Fail && t.CreateTime < DateTime.Now.AddMonths(-3), limit: batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待归档任务";
                return response;
            }

            var models = list.Select(x => new TaskFailedHistory()
            {
                RefID = x.ID.ToString(),
                MallID = x.MallID,
                TaskTime = x.CreateTime,
                Content = x.ToJson(),
                TableName = nameof(BatchBonusTask),
            }).ToList();
            await taskFailedHistoryRepo.CreateBatchAsync(models);
            var ids = list.Select(x => x.ID).ToArray();
            await batchBonusTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID), WriteConcern.Acknowledged);

            response.Code = CodeEnum.Success.GetValue();
            response.Message = $"失败任务归档，成功: {ids.Length}";
            return response;
        }

        /// <summary>
        /// 推送待执行任务至TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            var list = await batchBonusTaskRepo.GetListAsync(t => t.ProcessState == Enum.ProcessState.NotProcess, limit: batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            var requests = list.Select(x => new StagingRequestInt64
            {
                AppID = _appID,
                Data = x.ID,
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为ProcessState不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await batchBonusTaskRepo.UpdateManyAsync(x => failedIds.Contains(x.ID), BatchBonusTaskRepo.Update
                        .Set(x => x.UpdateTime, DateTime.Now),
                    writeConcern: WriteConcern.Acknowledged);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await batchBonusTaskRepo.UpdateManyAsync(x => successIds.Contains(x.ID), BatchBonusTaskRepo.Update
                    .Inc(x => x.ProcessState, ProcessState.Processing)
                    .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
            
            response.Code = CodeEnum.Success.GetValue();
            response.Message = $"推送待执行任务，成功: {result.SucceededCount}, 失败: {result.FailedCount()}";
            return response;
        }
        
        public static async Task BatchBonusJob()
        {
            var bt = await batchBonusTaskRepo.FindOneAndUpdateAsync(t => t.ProcessState == Enum.ProcessState.NotProcess, BatchBonusTaskRepo.Update.Set("ProcessState", Enum.ProcessState.Processing));
            if (bt == null)
            {
                // 当前未查询到任务，则间隔1秒后继续
                // System.Threading.Thread.Sleep(1000);
                return;
            }
            var request = new StagingRequestInt64
            {
                Data = bt.ID,
                MallID = bt.MallID
            };
            var jre = await StagingServiceFactory.Instance.SendAsync(request);
            if (!jre.IsSuccess)
            {
                await batchBonusTaskRepo.FindOneAndUpdateAsync(t => t.ID == bt.ID, BatchBonusTaskRepo.Update.Set("ProcessState", Enum.ProcessState.NotProcess));
            }
        }

        /// <summary>
        /// 检查任务是否处理完成
        /// </summary>
        /// <returns></returns>
        public static async Task CheckTaskPollIsOver()
        {
            //bool isOver = false;
            //Loger.GetInstance.LogInfo("当前有" + MemberOpenManage.TaskPoll.Count + "条进行中任务");
            //System.Threading.Thread.Sleep(10000);
            //do
            //{
            //    Loger.GetInstance.LogInfo("当前有" + MemberOpenManage.TaskPoll.Count + "条进行中任务");
            //    if (MemberOpenManage.TaskPoll.Count == 0)
            //    {
            //        isOver = true;
            //    }
            //}
            //while (!isOver);
            //Loger.GetInstance.LogInfo("服务停止完成");
        }

    }
}
