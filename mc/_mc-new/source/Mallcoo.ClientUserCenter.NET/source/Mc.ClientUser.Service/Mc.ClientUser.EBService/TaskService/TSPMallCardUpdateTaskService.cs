using System;
using System.Configuration;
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
using Mc.Mall.Enum;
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
    public class TSPMallCardUpdateTaskService
    {
        private readonly string _defaultSuffix = "MallCardUpdateTask";
        private readonly string _defaultRouteUrl = "/MallCardUpdateTask/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly MallCardUpdateTaskRepo mallCardUpdateTaskRepo = RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();

        /// <summary>
        /// 任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            var list = await mallCardUpdateTaskRepo.GetListAsync(t => t.SyncState == SyncState.Processing
            && t.Status == Mall.Enum.Status.Normal
            && t.LockSate == 0,
                limit: batchLimit);

            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            var requests = list.Select(x => new StagingRequestInt64
            {
                Data = x.ID,
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl,
                AppID = ConfigurationManager.AppSettings["TSP.AppID.MallCardUpdateTask"]
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await mallCardUpdateTaskRepo.UpdateManyAsync(x => failedIds.Contains(x.ID), MallCardUpdateTaskRepo.Update
                        .Set(x => x.UpdateTime, DateTime.Now),
                        writeConcern: WriteConcern.Acknowledged);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await mallCardUpdateTaskRepo.UpdateManyAsync(x => successIds.Contains(x.ID), MallCardUpdateTaskRepo.Update
                    .Set(x => x.LockSate, 1)
                    .Set(x => x.StartTime, DateTime.Now)
                    .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);

            response.Code = CodeEnum.Success.GetValue();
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
                var item = await mallCardUpdateTaskRepo.GetAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"MallCardUpdateTask|不存在（{id}）";
                    return response;
                }

                await DequeueAsync(item);
                return response;
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"MallCardUpdateTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                return response;
            }
        }

        private static async Task ExecuteEventBusTask(Entity.Task.MallCardUpdateTask item)
        {
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == item.MallID && t.UID == item.UserID && t.IsBindUser == true && t.Status == Status.Normal);
            if (mallCard == null)
            {
                return;
            }

            try
            {
                var mcdmodel = await ThirdPartAgent.Business.UserInfoMapBusinese.SyncMallCard(mallCard.MallID, mallCard);
            }
            catch (Exception ex)
            {

            }
        }

        private static async Task DequeueAsync(Mc.ClientUser.Entity.Task.MallCardUpdateTask ebTask)
        {
            try
            {
                //TODO 执行
               await ExecuteEventBusTask(ebTask);
                
            }
            catch (Exception ex)
            {
               
            }

            await mallCardUpdateTaskRepo.DeleteOneAsync(t => t.ID == ebTask.ID);
        }
    }
}
