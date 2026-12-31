using System;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.EBService.MpExportTacticCenter;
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
    public class TSPReturnFullGiftBusTaskService
    {
        private readonly string _defaultSuffix = "ReturnFullGiftBusTask";
        private readonly string _defaultRouteUrl = "/ReturnFullGiftBusTask/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly ReturnFullGiftBusTaskRepo returnFullGiftBusTaskRepo = RepositoryContainer.Resolve<ReturnFullGiftBusTaskRepo>();

        /// <summary>
        /// 任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 10)
        {
            var response = new ResponseModel();
            var list = await returnFullGiftBusTaskRepo.GetListAsync(batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            var requests = list.Select(x => new StagingRequestInt64
            {
                Data = x.ID,
                Suffix = "ReturnFullGiftBusTask",
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await returnFullGiftBusTaskRepo.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await returnFullGiftBusTaskRepo.EnqueueSuccessAsync(successIds);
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
                var item = await returnFullGiftBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"ReturnFullGiftBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"ReturnFullGiftBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await returnFullGiftBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> ExecuteEventBusTask(Entity.Task.ReturnFullGiftBusTask item)
        {
           return await ReturnFullGiftTacticCenter.ReturnFullGiftManager.Exec(item);
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.ReturnFullGiftBusTask ebTask)
        {
            var response = new ResponseModel();

            try
            {
                //TODO 执行
                response = await ExecuteEventBusTask(ebTask);
                if (response.Code == CodeEnum.Success.GetValue())
                {
                    await returnFullGiftBusTaskRepo.DeleteOneAsync(t => t.ID == ebTask.ID);
                }
                else
                {
                    await returnFullGiftBusTaskRepo.DequeueFailedAsync(ebTask.ID, response.Message);
                }
            }
            catch (Exception ex)
            {
                await returnFullGiftBusTaskRepo.DequeueFailedAsync(ebTask.ID, "系统异常：" + ex.Message);
            }

            return response;
        }
    }
}
