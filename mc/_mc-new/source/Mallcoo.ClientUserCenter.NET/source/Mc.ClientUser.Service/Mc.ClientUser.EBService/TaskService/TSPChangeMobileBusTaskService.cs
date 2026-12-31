using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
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
    public class TSPChangeMobileBusTaskService
    {
        private readonly string _defaultSuffix = "ChangeMobileBusTask";
        private readonly string _defaultRouteUrl = "/ChangeMobile/Dequeue";

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly ChangeMobileBusTaskRepo changeMobileBusTaskRepo = RepositoryContainer.Resolve<ChangeMobileBusTaskRepo>();
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
        private static readonly AddMemberRepo addMemberRepo = RepositoryContainer.Resolve<AddMemberRepo>();
        private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static readonly ProjectConfigRepo projectConfigRepo = RepositoryContainer.Resolve<ProjectConfigRepo>();
        /// <summary>
        /// 任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            var list = await changeMobileBusTaskRepo.GetListAsync(batchLimit);
            if (list == null || list.Count == 0)
            {
                response.Code = 1;
                response.Message = "无待执行任务";
                return response;
            }

            var requests = list.Select(x => new StagingRequestInt64
            {
                Data = x.ID,
                Suffix = "ChangeMobileBusTask",
                MallID = x.MallID,
                RouteUrl = _defaultRouteUrl
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await changeMobileBusTaskRepo.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await changeMobileBusTaskRepo.EnqueueSuccessAsync(successIds);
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
                var item = await changeMobileBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"ChangeMobileBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"ChangeMobileBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await changeMobileBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.ChangeMobileBusTask task)
        {
            var response = new ResponseModel();

            //TODO 执行
            response = await ExecuteTask(task);
            
            if (response.Code == CodeEnum.Success.GetValue())
            {
                await changeMobileBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
            }
            //接口超时
            else if (response.Code == CodeEnum.TimeOut.GetValue())
            {
                await changeMobileBusTaskRepo.UnDequeueAsync(task.ID);
            }
            else
            {
                //失败
                // 结束状态返回给TSP相当于成功
                response.Code = CodeEnum.Success.GetValue();
                await changeMobileBusTaskRepo.DequeueFailedAsync(task.ID, response.Message);
            }

            return response;
        }

        private static async Task<ResponseModel> ExecuteTask(Entity.Task.ChangeMobileBusTask item)
        {
            var response = new ResponseModel();

            var mall = await mallRepo.GetAsync(t => t.ID == item.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                response.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                response.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return response;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(item.MallID));
            if (projectConfig == null)
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = "商场基础配置未完成—projectConfig不存在";
                return response;
            }

            var userContext = await ThirdPartContext.GetUserHelper(item.MallID);

            var user = await userContext.GetUserByID(item.MallID, item.UserID);
            if (user == null)
            {
                response.Code = CodeEnum.UserIsNull.GetValue();
                response.Message = "用户不存在";
                return response;
            }

            var userhas = await userContext.GetUserByMobile(item.MallID, item.NewMobile);
            if (userhas != null)
            {
                response.Code = CodeEnum.UserPhoneIsRegistered.GetValue();
                response.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return response;
            }

            var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == item.MallID && t.UID == user.ID && t.IsBindUser == true && t.Status != Status.Deleted);
            if (mallCardList?.Count > 1)
            {
                //会员卡异常
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = "线上会员卡异常";
                return response;
            }

            var mallCard = await userContext.GetMallCard(item.MallID, item.UserID);
            if (mallCard == null)
            {
                //不存在会员时，查询是否有失败的异步开卡并修改手机号
                var addMember = await addMemberRepo.GetAsync(t => t.MallID == item.MallID && t.UID == user.ID && t.SyncState == SyncState.Processing, readPreference: ReadPreference.PrimaryPreferred);
                if (addMember != null)
                {
                    //会员卡异常
                    response.Code = CodeEnum.MallCardOpenProcessing.GetValue();
                    response.Message = CodeEnum.MallCardOpenProcessing.GetDesc();
                    return response;
                }

                //修改手机号
                await UserBusniess.ChangeOnlineUserMobile(projectConfig, mall, null, item.MallID, user.ID, item.NewMobile, user.Mobile, item.CreatorID,item.Creator);

                return response;
            }
            string changeMobileKey = string.Format("{0}{1}", item.MallID, item.UserID);
            var result = await userContext.ChangeUserMobile(mallCard, item.MallID, item.UserID, item.NewMobile, user.Mobile, item.CreatorID, item.Creator);
            if (result.DStatus == 1)
            {
                await UserBusniess.ChangeOnlineUserMobile(projectConfig, mall, mallCard, item.MallID, user.ID, item.NewMobile, user.Mobile, item.UpdatorID, item.Updator);
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
            }
            else if(result.DStatus != CodeEnum.TimeOut.GetValue())
            {
                await UniqueIndexCache.Instance.RemoveByOneDays(1, changeMobileKey);
            }

            response.Code = result.DStatus;
            response.Message = result.Message;

            return response;
        }
    }
}
