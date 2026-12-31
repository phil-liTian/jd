using Mallcoo.Extensions;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Repository;
using NLog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService
{
    public class TSPWxWhiteBoxJoinRewardBusTaskService
    {
        private readonly string _defaultRouteUrl = "/WxWhiteBoxJoinRewardBusTask/Dequeue";
        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly WxWhiteBoxJoinRewardPendingTaskRepo repo = RepositoryContainer.Resolve<WxWhiteBoxJoinRewardPendingTaskRepo>();
        private static readonly WxWhiteBoxJoinRewardPendingTaskLogRepo logRepo = RepositoryContainer.Resolve<WxWhiteBoxJoinRewardPendingTaskLogRepo>();

        /// <summary>
        /// 批量推送待发放积分任务到 TSP（只推送 UserID > 0 的记录）
        /// </summary>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 50)
        {
            var response = new ResponseModel();
            var list = await repo.GetPendingListAsync(batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            var requests = list.Select(x => new StagingRequestInt64
            {
                Data = x.ID,
                Suffix = "WxWhiteBoxJoinRewardBusTask",
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await repo.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await repo.EnqueueSuccessAsync(successIds);

            response.Code = 1;
            response.Message = $"推送待执行任务，成功: {result.SucceededCount}, 失败: {result.FailedCount()}";
            return response;
        }

        /// <summary>
        /// TSP 单任务回调 —— 发放积分
        /// </summary>
        public async Task<ResponseModel> DequeueAsync(long id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await repo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"WxWhiteBoxJoinRewardBusTask|不存在（{id}）";
                    return response;
                }

                return await ExecuteAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"WxWhiteBoxJoinRewardBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await repo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> ExecuteAsync(Entity.Task.WxWhiteBoxJoinRewardPendingTask task)
        {
            var response = new ResponseModel();
            try
            {
                if (task.UserID <= 0)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = "UserID 尚未回填，跳过";
                    await repo.UnDequeueAsync(task.ID);
                    return response;
                }

                var refId = $"{task.Mobile}_{task.ActivityID}";
                var bonusRequest = new BonusPostRequest()
                {
                    MallID = task.MallID,
                    UserID = task.UserID,
                    Bonus = task.RewardPoints,
                    BonusAction = BonusAction.WxWhiteBoxJoinReward,
                    RefID = refId,
                    Reason = "微信商圈小白盒入会有礼",
                    BusinessSourceID= 10007,
                    BusinessSourceData= task.ActivityID
                };

                var bonusRes = await Mc.ClientUser.Service.BonusService.ModifyVipBonus(bonusRequest);

                if (bonusRes.Code == CodeEnum.Success.GetValue()
                    || bonusRes.Code == CodeEnum.RepeatSubmit.GetValue())
                {
                    await ArchiveSuccessAsync(task);
                    response.Code = 1;
                    return response;
                }

                await repo.DequeueFailedAsync(task.ID, bonusRes.Message);
                response.Code = bonusRes.Code;
                response.Message = bonusRes.Message;
            }
            catch (Exception ex)
            {
                await repo.DequeueFailedAsync(task.ID, "系统异常：" + ex.Message);
                response.Code = CodeEnum.Error.GetValue();
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// 发放成功：写入归档表后删除待发放任务；失败不走此方法，任务留在原表
        /// </summary>
        private static async Task ArchiveSuccessAsync(Entity.Task.WxWhiteBoxJoinRewardPendingTask task)
        {
            await logRepo.InsertAsync(new Entity.Task.WxWhiteBoxJoinRewardPendingTaskLog()
            {
                TaskID = task.ID,
                GroupID = task.GroupID,
                UserBusinessID = task.UserBusinessID,
                MallID = task.MallID,
                MiniOpenID = task.MiniOpenID,
                WxCode = task.WxCode,
                MemberCardTemplateID = task.MemberCardTemplateID,
                Mobile = task.Mobile,
                UserID = task.UserID,
                ActivityID = task.ActivityID,
                RewardPoints = task.RewardPoints,
                ProcessState = ProcessState.Success,
                RunNumber = task.RunNumber,
                RunTime = task.RunTime,
                TaskCreateTime = task.CreateTime
            });
            await repo.DeleteOneAsync(t => t.ID == task.ID);
        }
    }
}
