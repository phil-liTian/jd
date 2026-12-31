using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MemberOpenCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.HF;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.Service.TaskService.CRMSyncTask
{
    /// <summary>
    /// 第三方CRM同步处理服务
    /// </summary>
    public class CRMSyncService
    {
        private const string _defaultRouteUrl = "/api/dequeuev2";
        
        private readonly string _appID;
        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly TaskFailedHistoryRepo taskFailedHistoryRepo = RepositoryContainer.Resolve<TaskFailedHistoryRepo>();
        
        public CRMSyncService(string appID)
        {
            _appID = appID;
        }

        private static List<long> ExcludesMallIds { get; set; } = new List<long>();
        private static List<long> IncludesMallIds { get; set; } = new List<long>();

        /// <summary>
        /// 初始化要排除的执行商场和需包含的商场，配置参数中不可同时指定
        /// </summary>
        public static void InitIncludeAndExcludeMallIds()
        {
            ExcludesMallIds = GetMallIdsFromConfiguration("MallID.Excludes");
            IncludesMallIds = GetMallIdsFromConfiguration("MallID.Includes");
        }
        
        #region 仓储
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }

        private static AddMemberLogRepo addMemberLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberLogRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private static MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private static ThirdPartMemberBindTaskRepo thirdPartMemberBindTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartMemberBindTaskRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 同步最大次数
        /// </summary>
        //private const int SyncTimes = 5;
        //private static List<Task> taskList = new List<Task>();

        /// <summary>
        /// 查询会员创建状态（第三方CRM异步开卡提示）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMemberStateResponse> GetMemberState(GetMemberStateRequest request)
        {
            GetMemberStateResponse res = new GetMemberStateResponse();
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            long uid = 0;

            if (!string.IsNullOrEmpty(request.OauthID))
            {
                var usersns = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == request.OauthID && t.Status == Mall.Enum.Status.Normal);
                if (usersns != null)
                {
                    uid = usersns.UserID;
                }
            }
            else if (!string.IsNullOrEmpty(request.Token))
            {
                var usertoken = await UserBusniess.GetUserCEByToken(request.Token);
                if (usertoken != null)
                {
                    uid = usertoken.UID;
                }
            }
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == uid);
            if (mallcard != null)
            {
                res.Data = SyncState.Success;
                return res;
            }

            var addmember = await addMemberRepo.GetAsync(t => t.UID == uid && t.MallCardID == 0 && t.MallID == request.MallID && t.ProjectType == projectConfig.ID && t.Status == Mall.Enum.Status.Normal);
            if (addmember != null)
            {
                res.Data = addmember.SyncState;
            }
            else
            {
                res.Data = SyncState.NotExis;
            }
            return res;
        }
        /// <summary>
        /// 重新开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ReCreateMallcard(ReCreateMallcardRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (mallcard != null)
            {
                res.Code = CodeEnum.UserIsMember.GetValue();
                res.Message = CodeEnum.UserIsMember.GetDesc();
                return res;
            }
            if (!string.IsNullOrEmpty(request.UserInfo))
            {
                UserInfo userinfo = new UserInfo();
                await UserInfoBusiness.MergeUserInfo(request.MallID, userinfo, request.UserInfo);
                var addmember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1);
                if (addmember != null)
                {
                    UserInfoBusiness.MergeAddMember(addmember, userinfo);
                    addmember.SyncState = SyncState.Processing;
                    addmember.SyncTimes = 0;
                    addmember.LockSate = 0;
                    await addMemberRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, addmember);
                }
                else
                {
                    res.Code = CodeEnum.Error.GetValue();
                    res.Message = "用户未开过卡或已经存在会员卡";
                }
            }
            else
            {
                //var addmember = await addMemberRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail);
                var addmember = await addMemberRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Fail && t.LockSate == 1, AddMemberRepo.Update.Set("SyncState", SyncState.Processing).Set("SyncTimes", 0).Set("LockSate", 0));
            }
            return res;
        }

        private static List<long> GetMallIdsFromConfiguration(string key)
        {
            try
            {
                var value = ConfigurationManager.AppSettings.Get(key);
                if (value == null)
                {
                    return Enumerable.Empty<long>().ToList();
                }
                return value.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => long.TryParse(x, out var mallId) ? mallId : 0)
                    .Where(x => x > 0)
                    .ToList();
            }
            catch
            {
                return Enumerable.Empty<long>().ToList();
            }
        }

        /// <summary>
        /// 会员开卡作业
        /// </summary>
        /// <returns></returns>
        public static async Task MemberJob()
        {
            try
            {
                if (MemberOpenManage.IsTaskMax())
                {

                    System.Threading.Thread.SpinWait(1000);
                    Loger.GetInstance.LogInfo(string.Format("Task最大任务书{0}，Task队列数量{1}", MemberOpenManage.Max, MemberOpenManage.TaskPoll.Count()));
                    return;
                }

                var filterList = new List<FilterDefinition<AddMember>>
                {
                    // t.SyncState == SyncState.Processing
                    // && t.Status == Mall.Enum.Status.Normal
                    // && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-2)))
                    AddMemberRepo.Filter.Eq(t=>t.SyncState, SyncState.Processing),
                    AddMemberRepo.Filter.Eq(t=>t.Status, Mall.Enum.Status.Normal),
                    AddMemberRepo.Filter.Where(t=>(t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-2))))
                };
                if (IncludesMallIds != null && IncludesMallIds.Any())
                {
                    filterList.Add(AddMemberRepo.Filter.In(x => x.MallID, IncludesMallIds));
                }
                else if (ExcludesMallIds != null && ExcludesMallIds.Any())
                {
                    filterList.Add(AddMemberRepo.Filter.Nin(x => x.MallID, ExcludesMallIds));
                }
                var filter = AddMemberRepo.Filter.And(filterList);
                var update = AddMemberRepo.Update.Set(x => x.StartTime, DateTime.Now).Set(x => x.LockSate, 1);
                var item = await addMemberRepo.FindOneAndUpdateAsync(filter, update);
                if (item != null)
                {
                    //await MemberOpenManage.CreatMallCardBusiness(item);
                    MemberOpenManage.StartOne<AddMember>(item, MemberOpenManage.CreatMallCardBusiness);
                }
                else
                {
                    var starttime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// 会员同步
        /// </summary>
        /// <returns></returns>
        public static async Task MallCardUpdateJob()
        {
            try
            {
                if (MemberOpenManage.IsTaskMax())
                {

                    System.Threading.Thread.SpinWait(1000);
                    Loger.GetInstance.LogInfo(string.Format("Task最大任务书{0}，Task队列数量{1}", MemberOpenManage.Max, MemberOpenManage.TaskPoll.Count()));
                    return;
                }
                var item = await mallCardUpdateTaskRepo.FindOneAndUpdateAsync(t => t.SyncState == SyncState.Processing && t.Status == Mall.Enum.Status.Normal && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-5))), MallCardUpdateTaskRepo.Update.Set("StartTime", DateTime.Now).Set("LockSate", 1));
                if (item != null)
                {
                    MemberOpenManage.StartOne<MallCardUpdateTask>(item, MemberOpenManage.UpdateMallCardBusiness);
                }
                else
                {
                    var starttime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {

            }
        }
        
        /// <summary>
        /// 将三月前的失败任务归档到失败历史记录表
        /// </summary>
        /// <param name="limit"></param>
        public async Task<ResponseModel> ArchivingAsync(int batchLimit = 1000)
        {
            var response = new ResponseModel();
            var list = await mallCardSNSTaskRepo.GetListAsync(t => t.SyncState == SyncState.Fail && t.CreateTime < DateTime.Now.AddMonths(-3), limit: batchLimit);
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
                TableName = nameof(MallCardSNSTask),
            }).ToList();
            await taskFailedHistoryRepo.CreateBatchAsync(models);
            var ids = list.Select(x => x.ID).ToArray();
            await mallCardSNSTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID), WriteConcern.Acknowledged);

            response.Code = CodeEnum.Success.GetValue();
            response.Message = $"失败任务归档，成功: {ids.Length}";
            return response;
        }

        /// <summary>
        /// SNS平台会员同步任务推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<ResponseModel> EnqueueAsync(int batchLimit = 200)
        {
            var response = new ResponseModel();
            var list = await mallCardSNSTaskRepo.GetListAsync(t => t.SyncState == SyncState.Processing
                                                                   && t.Status == Mall.Enum.Status.Normal 
                                                                   && ((t.SNSType == Mall.Enum.SNSType.TMall && t.CreateTime < DateTime.Now.AddSeconds(-20)) || t.SNSType != Mall.Enum.SNSType.TMall) 
                                                                   && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddHours(-2))),
                limit: batchLimit);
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
                Suffix = x.SNSType.ToString(),
                RouteUrl = _defaultRouteUrl
            });

            var result = await StagingServiceFactory.Instance.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为ProcessState不设置，所以下次会继续推送
                _logger.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await mallCardSNSTaskRepo.UpdateManyAsync(x => failedIds.Contains(x.ID), MallCardSNSTaskRepo.Update
                        .Set(x => x.UpdateTime, DateTime.Now),
                    writeConcern: WriteConcern.Acknowledged);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await mallCardSNSTaskRepo.UpdateManyAsync(x => successIds.Contains(x.ID), MallCardSNSTaskRepo.Update
                    .Set(x => x.LockSate, 1)
                    .Set(x => x.StartTime, DateTime.Now)
                    .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
            
            response.Code = CodeEnum.Success.GetValue();
            response.Message = $"推送待执行任务，成功: {result.SucceededCount}, 失败: {result.FailedCount()}";
            return response;
        }

        /// <summary>
        /// 会员同步至SNS平台
        /// </summary>
        /// <returns></returns>
        public static async Task MallCardSNSJob()
        {
            try
            {
                if (MemberOpenManage.IsTaskMax())
                {

                    System.Threading.Thread.SpinWait(1000);
                    Loger.GetInstance.LogInfo(string.Format("Task最大任务书{0}，Task队列数量{1}", MemberOpenManage.Max, MemberOpenManage.TaskPoll.Count()));
                    return;
                }
                var item = await mallCardSNSTaskRepo.FindOneAndUpdateAsync(t => t.SyncState == SyncState.Processing && t.Status == Mall.Enum.Status.Normal && ((t.SNSType == Mall.Enum.SNSType.TMall && t.CreateTime < DateTime.Now.AddSeconds(-20)) || t.SNSType != Mall.Enum.SNSType.TMall) && (t.LockSate == 0 || (t.LockSate == 1 && t.StartTime < DateTime.Now.AddMinutes(-30))), MallCardSNSTaskRepo.Update.Set("StartTime", DateTime.Now).Set("LockSate", 1));
                if (item != null)
                {
                    //MemberOpenManage.StartOne<MallCardSNSTask>(item, MemberOpenManage.MallCardSNSBusiness);
                    var request = new StagingRequestInt64
                    {
                        Data = item.ID,
                        MallID = item.MallID
                    };
                    var result = await StagingServiceFactory.Instance.SendAsync(request);
                    if (result.IsSuccess)
                    {
                        item.UpdateTime = DateTime.Now;
                        item.SyncMessage = "已推送";
                        await mallCardSNSTaskRepo.UpdateOneAsync(t => t.ID == item.ID, item);
                    }
                    else
                    {
                        await mallCardSNSTaskRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, x => x.Set(s => s.SyncMessage, result.Exception));
                    }
                    return;
                }
                else
                {
                    var starttime = DateTime.Now;
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// 检查任务是否处理完成
        /// </summary>
        /// <returns></returns>
        public static async Task CheckTaskPollIsOver()
        {
            bool isOver = false;
            Loger.GetInstance.LogInfo("当前有" + MemberOpenManage.TaskPoll.Count + "条进行中任务");
            System.Threading.Thread.Sleep(10000);
            //do
            //{
            //    Loger.GetInstance.LogInfo("当前有" + MemberOpenManage.TaskPoll.Count + "条进行中任务");
            //    if (MemberOpenManage.TaskPoll.Count == 0)
            //    {
            //        isOver = true;
            //    }
            //}
            //while (!isOver);
            Loger.GetInstance.LogInfo("服务停止完成");
        }
        /// <summary>
        /// 积分作业
        /// </summary>
        /// <returns></returns>
        public static async Task BonusJob()
        {

        }
    }
}
