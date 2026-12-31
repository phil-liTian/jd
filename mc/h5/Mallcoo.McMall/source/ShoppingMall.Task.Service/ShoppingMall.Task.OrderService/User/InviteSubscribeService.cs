using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.User.Model;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web;
using ShoppingMall.Task.OrderService.Model.MQ.PublishBody;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Web.Util.Custom;

namespace ShoppingMall.Task.OrderService.User
{
    /// <summary>
    /// 邀请开卡消息订阅
    /// </summary>
    public class InviteSubscribeService
    {
        #region GetInstance
        private static Lazy<InviteSubscribeService> _instance = new Lazy<InviteSubscribeService>(() => new InviteSubscribeService());
        public static InviteSubscribeService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 邀请记录
        /// </summary>
        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();

        /// <summary>
        /// 用户开卡事件记录表
        /// </summary>
        UserMallCardRecordRepository userMallCardRecordRep => RepositoryContainer.Resolve<UserMallCardRecordRepository>();

        /// <summary>
        /// 用户userno映射表
        /// </summary>
        public static UserNoRecordRepository userNoRecordRep => RepositoryContainer.Resolve<UserNoRecordRepository>();



        private DrpCustomerBindTaskRepository drpCustomerBindTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpCustomerBindTaskRepository>();

        /// <summary>
        /// 私定二维码 生成记录
        /// </summary>
        QRRecordRepository qrRecordRep => RepositoryContainer.Resolve<QRRecordRepository>();

        /// <summary>
        /// 用户来源（仅酉无忌）
        /// </summary>
        CustomUserSourceRepository customUserSourceRep=> RepositoryContainer.Resolve<CustomUserSourceRepository>();
        #endregion

        #region 用户注册事件订阅 - 分销员绑定

        /// <summary>
        /// 用户注册事件订阅 - 分销员绑定 - 是否已订阅
        /// </summary>
        private bool isUserRegisterForDistribution = false;

        /// <summary>
        /// 用户注册事件订阅 - 分销员绑定 - 绑定注册事件 MQ queue 
        /// </summary>
        private readonly string USER_REGISTER_FOR_DISTRIBUTION_QUEUE = "shopping.registeruser.distributionbinding";
        #endregion


        /// <summary>
        /// 用户开卡 MQ exchange 
        /// </summary>
        private readonly string _EXCHANGE = "user";

        /// <summary>
        /// 电商绑定开卡事件 MQ queue 
        /// </summary>
        private readonly string _QUEUE = "shopping.mallcard";

        /// <summary>
        /// 用户开卡 routekey
        /// </summary>
        private readonly string _BINDKEY = "user.mallcard";

        /// <summary>
        /// 是否已经订阅
        /// </summary>
        private static bool isSubscribe = false;

        /// <summary>
        /// 用户开卡事件订阅
        /// </summary>
        public void MallCardSubcribe()
        {
            if (isSubscribe)
            {
                return;
            }
            isSubscribe = MQHelper.Subscribe<string>(_QUEUE, _BINDKEY, (x) =>
            {
                return Received(x);
            }, _EXCHANGE);

            return;
        }

        /// <summary>
        /// 消息接受
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private bool Received(string m)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(m))
                {
                    return true;
                }
                var x = Newtonsoft.Json.JsonConvert.DeserializeObject<UserMallCardModel>(m);
                AddRecord(x);
                return CustomInvite(x);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"用户开卡事件订阅报错，错误信息：{ex.ToString()}");
            }
            return true;
        }

        /// <summary>
        /// 消息记录
        /// </summary>
        /// <param name="x"></param>
        private void AddRecord(UserMallCardModel x)
        {
            if (x.BusinessSourceID != 28888 && x.BusinessSourceID != 28889 && x.BusinessSourceID != 28899 && x.BusinessSourceID != 28887)
            {
                return;
            }
            var entity = new UserMallCardRecord();
            entity.Creator = "task任务";
            entity.Updator = "task任务";
            entity.InviteTime = x.CreateTime;
            entity.MallID = x.MallID;
            entity.UID = x.UID;
            entity.BusinessSourceData = string.IsNullOrWhiteSpace(x.BusinessSourceData) ? x.BusinessSourceData : HttpUtility.UrlDecode(x.BusinessSourceData);
            entity.BusinessSourceID = x.BusinessSourceID;
            entity.CreateTime = DateTime.Now;
            entity.UpdateTime = DateTime.Now;
            userMallCardRecordRep.Insert(entity);
        }

        /// <summary>
        /// 定制业务处理
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        private bool CustomInvite(UserMallCardModel m)
        {
            //不是电商 业务开卡 直接返回
            if (m.BusinessSourceID != 28888 && m.BusinessSourceID != 28889 && m.BusinessSourceID != 28899 && m.BusinessSourceID != 28887) { return true; }
            //没有邀请人 不处理
            if (string.IsNullOrWhiteSpace(m.BusinessSourceData)) { return true; }


            var count = inviteRecordRep.Count(x => x.InviteeUID == m.UID && m.MallID == x.MallID);
            //如数据已存在，不再保存
            if (count > 0) { return true; }

            long inviterUID = GetUID(m, out string userCode);
            if (inviterUID == 0 && m.BusinessSourceID != 28889) { return true; }
            var entity = new InviteRecord();
            entity.Creator = "task任务";
            entity.Updator = "task任务";
            entity.InviteTime = m.CreateTime;
            entity.MallID = m.MallID;
            entity.InviteeUID = m.UID;
            entity.InviteeMoblie = m.Mobile;
            entity.BusinessSourceID = m.BusinessSourceID.ToString();
            entity.UID = inviterUID;
            entity.UserCode = userCode;

            inviteRecordRep.Insert(entity);
            return true;
        }

        /// <summary>
        /// 获取UID
        /// </summary>
        /// <param name="businessSourceData"></param>
        /// <returns></returns>
        private long GetUID(UserMallCardModel m, out string userCode)
        {
            BusinessSourceData_MallCard data = null;
            userCode = "";
            try
            {
                m.BusinessSourceData = string.IsNullOrWhiteSpace(m.BusinessSourceData) ? m.BusinessSourceData : HttpUtility.UrlDecode(m.BusinessSourceData);
                data = JsonConvert.DeserializeObject<BusinessSourceData_MallCard>(m.BusinessSourceData);
                if (string.IsNullOrWhiteSpace(data.InviterCode)) { return 0; }
                if (m.BusinessSourceID == 28888)
                {
                    return userNoRecordRep.Get(x => x.CustomNo == data.InviterCode)?.UID ?? 0;
                }
                else if (m.BusinessSourceID == 28899)
                {
                    var qrRecord = qrRecordRep.Get(x => x.MallID == m.MallID && x.UniqueCode == data.InviterCode);
                    return qrRecord?.UID ?? 0;
                }

                userCode = data.InviterCode;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"用户开卡事件订阅报错，错误信息：{ex.ToString()}");
                return 0;
            }

            return 0;

        }

        /// <summary>
        /// 邀请数据补充完整
        /// </summary>
        public async Task<JobResponse> RecordReplenish()
        {
            var result = new JobResponse();
            var startDate = DateTime.Now.AddDays(-3);
            var records = inviteRecordRep.GetList(x => x.Status == Mallcoo.Lib.Enum.Status.Freezed && x.CreateTime >= startDate, sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Descending, limit: 50);
            if (records.Count == 0) { return result; }

            var request = new GetUserBatchRequest();
            request.GetList = new List<GetUserBatchModel>();
            foreach (var item in records)
            {
                if (item.BusinessSourceID == "28889")
                {
                    var resp = await GetUserByCodeService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.GetUserByCodeRequest
                    {
                        ProjectID = item.MallID,
                        UserCode = item.UserCode
                    }, item.MallID, item.UserCode);

                    item.UID = resp.Data?.UserID ?? 0;
                    inviteRecordRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.UID, item.UID));
                }
                if (!request.GetList.Exists(x => x.ParaValue == item.UID + ""))
                {
                    request.GetList.Add(new GetUserBatchModel
                    {
                        MallID = item.MallID,
                        ParaType = 1,
                        ParaValue = item.UID + "",
                        RefID = item.UID + ""
                    });
                }
                if (!request.GetList.Exists(x => x.ParaValue == item.InviteeUID + ""))
                {
                    request.GetList.Add(new GetUserBatchModel
                    {
                        MallID = item.MallID,
                        ParaType = 1,
                        ParaValue = item.InviteeUID + "",
                        RefID = item.InviteeUID + ""
                    });
                }
            }

            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(request);
            if (res.Code != 1)
            {
                result.Code = -1;
                result.Message = res.Message;
                return result;
            }

            foreach (var record in records)
            {
                var user = res.Data.UserBatchDic[record.UID + ""] ?? new UserBatchCModel();
                var inviteeUser = res.Data.UserBatchDic[record.InviteeUID + ""] ?? new UserBatchCModel();
                inviteRecordRep.UpdateOne(x => x.ID == record.ID, x => x.Set(t => t.Name, user.NickName).Set(t => t.Moblie, user.Mobile)
                     .Set(t => t.Invitee, inviteeUser.NickName).Set(t => t.InviteeMoblie, inviteeUser.Mobile).Set(t => t.InviteeAvatar, inviteeUser.Avatar)
                     .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Normal).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "数据补充任务"));
                drpCustomerBindTaskRep.Insert(new Entity.Custom.YOD.TaskEntity.DrpCustomerBindTask(record.MallID, record.UID, record.InviteeUID, record.BusinessSourceID == "28899" || record.BusinessSourceID == "28887"));
                //发布消息
                if (user.UserID == 0 || inviteeUser.UserID == 0)
                {
                    continue;
                }
                publish(record, user, inviteeUser);
            }
            return result;
        }

        /// <summary>
        /// 邀请成功消息发布 routekey
        /// </summary>
        private readonly string ROUTE_KEY = "shopping.invitesuccess";

        /// <summary>
        /// 发布消息
        /// </summary>
        /// <param name="record"></param>
        /// <param name="user"></param>
        /// <param name="inviteeUser"></param>
        private void publish(InviteRecord record, UserBatchCModel user, UserBatchCModel inviteeUser)
        {
            var body = new InviteSuccessNotifyBody();
            body.MallID = record.MallID;
            body.UID = record.UID;
            body.UName = user.NickName;
            body.Mobile = user.Mobile;
            body.InviteeUID = record.InviteeUID;
            body.InviteeName = inviteeUser.NickName;
            body.InviteeMobile = inviteeUser.Mobile;
            body.SuccessTime = record.InviteTime;

            MQHelper.Publish<InviteSuccessNotifyBody>(body, ROUTE_KEY);
        }

        private static bool IsUserOpenSubcribe = false;


        /// <summary>
        /// 电商绑定注册事件 MQ queue 
        /// </summary>
        private readonly string _USER_OPEN_QUEUE = "shopping.registeruser.shopping";

        /// <summary>
        /// 用户注册 routekey
        /// </summary>
        private readonly string _USER_OPEN_BINDKEY = "usertopic.registeruser.*";

        /// <summary>
        /// 
        /// </summary>
        private readonly string _USER_EXCHANGE = "usertopic";

        /// <summary>
        /// 订单统计来源支持商场
        /// </summary>
        private readonly List<long> _MALLIDLIST = new List<long>() {
        10365,
        12317,
        12450
        };

        /// <summary>
        /// 用户开卡事件订阅
        /// </summary>
        public bool UserOpenSubcribe()
        {
            if (IsUserOpenSubcribe)
            {
                return IsUserOpenSubcribe;
            }
            IsUserOpenSubcribe = MQTopicHelper.Instance.mqClientTopic.Subscribe<string>(_USER_OPEN_QUEUE, _USER_EXCHANGE, _USER_OPEN_BINDKEY, (x) =>
             {
                 return ReceivedForUserOpen(x);
             });

            return IsUserOpenSubcribe;
        }

        private bool ReceivedForUserOpen(string m)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(m))
                {
                    return true;
                }
                var x = Newtonsoft.Json.JsonConvert.DeserializeObject<UserOpenModel>(m);
                AddRecord(x);
                return CustomInvite(x);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"电商绑定注册事件报错，错误信息：{ex.ToString()}");
            }
            return true;
        }

        private bool CustomInvite(UserOpenModel m)
        {
            //不是电商 业务开卡 直接返回
            if (m.BusinessSourceID != 28888 && m.BusinessSourceID != 28889 && m.BusinessSourceID != 28899 && m.BusinessSourceID != 28887) { return true; }
            //没有邀请人 不处理
            if (string.IsNullOrWhiteSpace(m.BusinessSourceData)) { return true; }


            var count = inviteRecordRep.Count(x => x.InviteeUID == m.ID && m.MallID == x.MallID);
            //如数据已存在，不再保存
            if (count > 0) { return true; }

            long inviterUID = GetUID(m, out string userCode);
            if (inviterUID == 0 && m.BusinessSourceID != 28889) { return true; }
            var entity = new InviteRecord();
            entity.Creator = "task任务";
            entity.Updator = "task任务";
            entity.InviteTime = m.CreateTime;
            entity.MallID = m.MallID;
            entity.InviteeUID = m.ID;
            entity.InviteeMoblie = m.Mobile;
            entity.InviteeAvatar = m.Avatar;
            entity.Invitee = m.NickName;
            entity.BusinessSourceID = m.BusinessSourceID.ToString();
            entity.UID = inviterUID;
            entity.UserCode = userCode;
            entity.InviteType = Enum.other.InviteTypeEnum.UserOpen;
            inviteRecordRep.Insert(entity);
            return true;
        }

        private long GetUID(UserOpenModel m, out string userCode)
        {
            BusinessSourceData_MallCard data = null;
            userCode = "";
            try
            {
                m.BusinessSourceData = string.IsNullOrWhiteSpace(m.BusinessSourceData) ? m.BusinessSourceData : HttpUtility.UrlDecode(m.BusinessSourceData);
                data = JsonConvert.DeserializeObject<BusinessSourceData_MallCard>(m.BusinessSourceData);
                if (string.IsNullOrWhiteSpace(data.InviterCode)) { return 0; }
                if (m.BusinessSourceID == 28888)
                {
                    return userNoRecordRep.Get(x => x.CustomNo == data.InviterCode)?.UID ?? 0;
                }
                else if (m.BusinessSourceID == 28899)
                {
                    var qrRecord = qrRecordRep.Get(x => x.MallID == m.MallID && x.UniqueCode == data.InviterCode);
                    return qrRecord?.UID ?? 0;
                }

                userCode = data.InviterCode;
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"电商绑定注册事件报错，错误信息：{ex.ToString()}");
                return 0;
            }

            return 0;
        }

        private void AddRecord(UserOpenModel x)
        {
            //保存用户来源
            SaveUserSource(x);

            if (x.BusinessSourceID != 28888 && x.BusinessSourceID != 28889 && x.BusinessSourceID != 28899 && x.BusinessSourceID != 28887)
            {
                return;
            }
            var entity = new UserMallCardRecord();
            entity.Creator = "task任务";
            entity.Updator = "task任务";
            entity.InviteTime = x.CreateTime;
            entity.MallID = x.MallID;
            entity.UID = x.ID;
            entity.BusinessSourceData = string.IsNullOrWhiteSpace(x.BusinessSourceData) ? x.BusinessSourceData : HttpUtility.UrlDecode(x.BusinessSourceData);
            entity.BusinessSourceID = x.BusinessSourceID;
            entity.CreateTime = DateTime.Now;
            entity.UpdateTime = DateTime.Now;
            userMallCardRecordRep.Insert(entity);
        }

        /// <summary>
        /// 添加用户来源
        /// </summary>
        /// <param name="x"></param>
        private void SaveUserSource(UserOpenModel x)
        {
            if (!_MALLIDLIST.Contains(x.MallID)) {
                return;
            }
            if (x.BusinessSourceID <= 0) {
                return;
            }
            customUserSourceRep.Insert(new Entity.Custom.CustomUserSource(x.MallID,x.ID,x.BusinessSourceID, YOSInstance.GetSourceType(x.BusinessSourceID)));
        }



        #region 用户注册事件订阅 - 分销员绑定
        /// <summary>
        /// 用户注册事件订阅 - 分销员绑定
        /// </summary>
        public JobResponse<string> UserRegisterForDistribution()
        {
            if (isUserRegisterForDistribution)
            {
                return JobResponse.Ok(null, "已经订阅过，无需再次订阅");
            }
            isUserRegisterForDistribution = MQTopicHelper.Instance.mqClientTopic.Subscribe<string>(USER_REGISTER_FOR_DISTRIBUTION_QUEUE, _USER_EXCHANGE, _USER_OPEN_BINDKEY, (x) =>
            {
                return ReceivedForDistribution(x);
            });

            return JobResponse.Ok(null, $"订阅结果：{isUserRegisterForDistribution}");
        }

        /// <summary>
        /// 用户注册事件订阅 - 分销员绑定 订阅事件处理
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private bool ReceivedForDistribution(string data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data))
                {
                    return true;
                }
                UserOpenModel userModel = Newtonsoft.Json.JsonConvert.DeserializeObject<UserOpenModel>(data);

                //分销员与客户绑定
                return DistributionBinding(userModel);
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"用户注册事件订阅分销员绑定任务报错，错误信息：{ex.ToString()}");
            }
            return true;
        }

        /// <summary>
        /// 分销员永久绑定
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns></returns>
        private bool DistributionBinding(UserOpenModel userModel)
        {
            //不是电商标准版-分销绑定 注册 直接返回
            if (userModel.BusinessSourceID != 10006) { return true; }
            Loger.GetInstance.LogInfo($"用户注册事件订阅分销员绑定任务，原始入参为：{JsonConvert.SerializeObject(userModel)}");
            //没有自定义数据 不处理
            if (string.IsNullOrWhiteSpace(userModel.BusinessSourceData)) { return true; }

            DistributerBindModel dbModel = JsonConvert.DeserializeObject<DistributerBindModel>(HttpUtility.UrlDecode(userModel.BusinessSourceData));
            if (dbModel == null || string.IsNullOrWhiteSpace(dbModel.DistributerNo)) { return true; }

            ShoppingMall.General.GeneralService.DistributionService.GetInstance.DisPermanentBinding(userModel.MallID, userModel.ID, dbModel.DistributerNo);
            return true;
        }
        #endregion
    }
}
