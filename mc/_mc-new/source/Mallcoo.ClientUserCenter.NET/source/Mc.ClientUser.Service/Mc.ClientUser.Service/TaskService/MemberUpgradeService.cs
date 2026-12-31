using System;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MallCardUpDeCenter;
using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    /// <summary>
    /// 会员升级服务实现
    /// </summary>
    public class MemberUpgradeService
    {
        private readonly string _appID;
        private readonly string _defaultSuffix = "MemberUpgrade";
        private readonly string _defaultRouteUrl = "/MemberUpgrade/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private readonly MallCardUpDeTaskRepo _mallCardUpDeTaskRepo = RepositoryContainer.Resolve<MallCardUpDeTaskRepo>();
        private readonly ConsBonusHistoryRepo _consBonusHistoryRepo = RepositoryContainer.Resolve<ConsBonusHistoryRepo>();

        public MemberUpgradeService(string appID)
        {
            _appID = appID;
        }

        /// <summary>
        /// 任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            if (string.IsNullOrWhiteSpace(_appID))
            {
                response.Code = -1;
                response.Message = "未配置顺序消息AppID";
                return response;
            }
            var list = await _mallCardUpDeTaskRepo.GetListAsync(batchLimit);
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
                Suffix = _defaultSuffix,
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl,
                IsSeqMsg = true,
                UniqueID = $"{x.MallID}_{x.UserID}",
                SequenceID = x.CreateTime.Ticks * 10 + x.UpDeTaskType.GetValue(), // TODO: 顺序待确认
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await _mallCardUpDeTaskRepo.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await _mallCardUpDeTaskRepo.EnqueueSuccessAsync(successIds);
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
                var item = await _mallCardUpDeTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"会员升级任务|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"会员升级任务|全局处理异常（{id}）";
                _logger.Error(ex,  response.Message);
                await _mallCardUpDeTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private async Task<ResponseModel> DequeueAsync(Entity.Task.MallCardUpDeTask item)
        {
            var response = new ResponseModel();
            try
            {
                var result = await GetMallCardUpDeModelAsync(item);

                if (result == null)
                {
                    response.Code = CodeEnum.Success.GetValue();
                    response.Message = "未获取到MallCardUpDeModel";
                    await _mallCardUpDeTaskRepo.UnDequeueAsync(item.ID);
                    return response;
                }

                if (result.Code != CodeEnum.Success.GetValue())
                {
                    await _mallCardUpDeTaskRepo.DequeueFailedAsync(item.ID, result.Message);
                    response.Code = CodeEnum.Success.GetValue(); // 返回给TSP作为成功，不需要重试和失败标记（因返回结果不能分类具体原因）
                    response.Message = $"获取到MallCardUpDeModel失败返回：{result.Code}, {result.Message}";
                    return response;
                }

                //成功后删除任务数据
                await _mallCardUpDeTaskRepo.DequeueSuccessAsync(item.ID);

                // 等级变更消息推送
                SendMessage(item);

                // 等级变更通知第三方平台
                await MallCardSNSTaskGenerateAsync(item);
                response.Code = CodeEnum.Success.GetValue();
                response.Message = "处理完成";
                return response;
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"会员升级任务|逻辑处理异常（{item?.ID}）, e: {ex.Message} | {ex.StackTrace}";
                _logger.Error(ex, response.Message);
                await _mallCardUpDeTaskRepo.DequeueFailedAsync(item.ID, $"e: {ex.Message} | {ex.StackTrace}");
                return response;
            }
        }

        /// <summary>
        /// 等级变更生成第三方平台任务
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private static async Task MallCardSNSTaskGenerateAsync(Entity.Task.MallCardUpDeTask item)
        {
            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask()
            {
                MallID = item.MallID,
                UserID = item.UserID,
                Act = 2
            });
        }

        /// <summary>
        /// 等级变更消息推送(忽略异常)
        /// </summary>
        /// <param name="item"></param>
        private void SendMessage(Entity.Task.MallCardUpDeTask item)
        {
            try
            {
                var request = new MessageCenter.Protocol.Std.MemberInfoRequest()
                {
                    //MallID = mallID,
                    UserId = item.UserID
                };
                Mc.MessageCenter.Client.Std.AppPushConsumerService.Instance.UpdateUserInfo(request);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"会员升级任务|推送消息异常（{item?.ID}）");
            }
        }

        /// <summary>
        /// 根据任务类型处理不同的升级逻辑
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task<ContractModel.ResponseModel<MallCardUpDeModel>> GetMallCardUpDeModelAsync(Entity.Task.MallCardUpDeTask item)
        {
            if (item.UpDeTaskType == UpDeTaskType.Normal)
            {
                return await MallCardUpDeManager.MallCardUP(item.MallID, item.UserID, item.OrderTime, item.CalculateTime);
            }
            
            if (item.UpDeTaskType == UpDeTaskType.Recalculate)
            {
                var consumeBonus = await _consBonusHistoryRepo.GetAsync(t => t.ID == item.ConsumeBonusID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (consumeBonus == null)
                {
                    return new ResponseModel<MallCardUpDeModel>()
                    {
                        Code = CodeEnum.Fail.GetValue(),
                        Message = "用户消费积分信息不存在"
                    };
                }

                var request = new MallCardUpDeRequest()
                {
                    MallID = item.MallID,
                    UserID = item.UserID,
                    ChangeDateTime = consumeBonus.CreateTime
                };
                return await MallCardUPDeService.MallCardUpDeGradeRecalculate(request);
            }

            return null;
        }
    }
}
