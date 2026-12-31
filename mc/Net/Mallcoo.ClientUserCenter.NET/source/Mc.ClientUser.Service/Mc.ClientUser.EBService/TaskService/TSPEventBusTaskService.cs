using System;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.EBService
{
    /// <summary>
    /// 
    /// </summary>
    public class TSPEventBusTaskService
    {
        private readonly string _defaultSuffix = "EventBusTask";
        private readonly string _defaultRouteUrl = "/EventBusTask/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly EventBusTaskRepo eventBusTaskRepo = RepositoryContainer.Resolve<EventBusTaskRepo>();
        private static readonly EventBusTaskLogRepo eventBusTaskLogRepo = RepositoryContainer.Resolve<EventBusTaskLogRepo>();
        private static readonly TaskFailedHistoryRepo taskFailedHistoryRepo = RepositoryContainer.Resolve<TaskFailedHistoryRepo>();

        /// <summary>
        /// 将三月前的失败任务归档到失败历史记录表
        /// </summary>
        /// <param name="limit"></param>
        public async Task<ResponseModel> ArchivingAsync(int batchLimit = 1000)
        {
            var response = new ResponseModel();
            var list = await eventBusTaskRepo.GetListAsync(t => t.ProcessState == ProcessState.Fail && t.CreateTime < DateTime.Now.AddMonths(-3), limit: batchLimit);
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
                TableName = nameof(Entity.Task.EventBusTask),
            }).ToList();
            await taskFailedHistoryRepo.CreateBatchAsync(models);
            var ids = list.Select(x => x.ID).ToArray();
            await eventBusTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID), WriteConcern.Acknowledged);

            response.Code = CodeEnum.Success.GetValue();
            response.Message = $"失败任务归档，成功: {ids.Length}";
            return response;
        }

        /// <summary>
        /// 任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            var list = await eventBusTaskRepo.GetListAsync(batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            //var ids= list.Select(t => t.ID).ToList();
            //await eventBusTaskRepo.EnqueueSuccessAsync(ids);

            //foreach (var item in list)
            //{
            //    await DequeueAsync(item.ID);
            //}

            var requests = list.Select(x => new StagingRequestInt64
            {
                Data = x.ID,
                Suffix = GetBusinessTypeSuffixForTSP(x.BusinessType),
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await eventBusTaskRepo.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await eventBusTaskRepo.EnqueueSuccessAsync(successIds);
            response.Code = 1;
            response.Message = $"推送待执行任务，成功: {result.SucceededCount}, 失败: {result.FailedCount()}";
            return response;
        }

        /// <summary>
        /// TSP单任务回调
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DequeueAsync(long id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await eventBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"EventBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"EventBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await eventBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        /// <summary>
        /// 根据BusinessType转换为对应的TSP的业务编码（和TSP约定）
        /// </summary>
        /// <param name="businessType"></param>
        /// <returns></returns>
        private string GetBusinessTypeSuffixForTSP(int businessType)
        {
            switch (businessType)
            {
                case 1: return $"{_defaultSuffix}_ConsumeBonus";
                case 2: return $"{_defaultSuffix}_PlusBonus";
                case 3: return $"{_defaultSuffix}_Third";
                case 4: return $"{_defaultSuffix}_OCR";
                case 5: return $"{_defaultSuffix}_OCR_Callback";
                default: return _defaultSuffix;
            }
        }

        private static async Task<ResponseModel> ExecuteEventBusTask(Entity.Task.EventBusTask item)
        {
            var response = new ResponseModel();
            switch (item.BusinessType)
            {
                case 1:
                    response = await ConsumeBonusCallBackManager.Exec(item);
                    break;
                case 2:
                    response = await EBService.UpdateBonusCallBackTacticCenter.UpdateBonusCallBackManager.Exec(item);
                    break;
                case 3:
                    response = await RegisterPUserCallBackManager.Exec(item);
                    break;
                case 4:
                    response = await EBService.ReceiptDiscernTacticCenter.ReceiptDiscernManager.Exec(item);
                    break;
                case 5:
                    response = await EBService.ReceiptDiscernBackTacticCenter.ReceiptDiscernBackManager.Exec(item);
                    break;
                case 10:
                    await eventBusTaskRepo.FindOneAndDeleteAsync(t => t.ID == item.ID);
                    break;
                default:
                    break;
            }
            return response;
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.EventBusTask ebTask)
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
            try
            {
                //TODO 执行
                response = await ExecuteEventBusTask(ebTask);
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
                    //2.执行次数大于等于4
                    if (((ebTask.BusinessType == 1 || ebTask.BusinessType == 2) && response.Code == Code.BonusCodeEnum.AboveLimit.GetValue())
                        || ebTask.RunNumber >= 4)
                    {
                        // 结束状态返回给TSP相当于成功
                        response.Code = CodeEnum.Success.GetValue();
                        await eventBusTaskRepo.DequeueFailedAsync(ebTask.ID, response.Message);
                    }
                    //R2024060525262: 消费积分失败时，结束状态返回给TSP相当于成功，向CRM或3RD接口调用返回态为失败时，除超时外，不再继续执行重试机制
                    //todo 未考虑兼容线下crm 502异常，目前crm 502状态下3rd返回了 code=0，按照目前机制也不会进行重试，需要改造识别出系统异常支持重试
                    //【用户中心】消费积分任务增加指定code结果的差异化异步处理流程  - 增加‘重复提交’返回支持重试
                    else if (ebTask.BusinessType == 1 && response.Code != CodeEnum.TimeOut.GetValue() && response.Message != "重复提交")
                    {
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
                eventBusTaskLog.IsSucess = false;
                eventBusTaskLog.Code = "-1";
                eventBusTaskLog.ErrMessage = "系统异常：" + ex.Message;
            }

            eventBusTaskLog.ExecuteAfterTime = DateTime.Now;
            await eventBusTaskLogRepo.InsertAsync(eventBusTaskLog);

            return response;
        }
    }
}
