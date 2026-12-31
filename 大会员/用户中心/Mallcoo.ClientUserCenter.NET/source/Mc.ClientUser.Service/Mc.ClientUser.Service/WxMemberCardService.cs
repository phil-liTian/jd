using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Entity.WinXin;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service
{
    public class WxMemberCardService
    {
        #region 仓储

        private static WxMemberUserSNSInfoRepo wxMemberUserSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberUserSNSInfoRepo>();
            }
        }
        private static WXOpenidAndMimiRepo wxOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private static WxMemberBusConfigRepo wxMemberBusConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberBusConfigRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static WxWhiteBoxJoinRewardPendingTaskRepo wxWhiteBoxJoinRewardPendingTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxWhiteBoxJoinRewardPendingTaskRepo>();
            }
        }
        private static WxWhiteBoxJoinRewardPendingTaskLogRepo wxWhiteBoxJoinRewardPendingTaskLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxWhiteBoxJoinRewardPendingTaskLogRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetWxMemberCardConfigResponse> GetWxMemberCardConfig(GetWxMemberCardConfigRequest request)
        {
            GetWxMemberCardConfigResponse res = new GetWxMemberCardConfigResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var response = await WxMemberCardBusiness.GetWxMemberCardConfig(request.MallID);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }

            res.Data = response.Data;
            return res;
        }

        /// <summary>
        /// 微信会员卡开卡回调通知（MALL_AUTH.ACTIVATE_CARD，会员积分服务授权）
        /// 入会有礼任务仅在本方法中落表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> WxMemberOpenCardNotify(WxUserCardOpenCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();

            var response = await WxMemberCardBusiness.GetWxMemberCardConfig(request.MallID);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }
            var wxConfig = response.Data;
            if (wxConfig == null || !wxConfig.IsOpen || string.IsNullOrEmpty(wxConfig.MemberCardTemplateID))
            {
                return res;
            }

            //防并发判断
            string key = string.Format("{0}{1}{2}", request.MallID, request.OpenID, request.Code);
            var isExisKey = await UniqueIndexCache.Instance.Exist(9, key);
            if (isExisKey)
            {
                res.Code = CodeEnum.TooFrequentSubmit.GetValue();
                res.Message = CodeEnum.TooFrequentSubmit.GetDesc();
                return res;
            }

            //调用Ops查询用户微信会员卡开卡信息接口
            var opRes = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardGetAsync(new OPService.WeixinCard.ContractModel.Requests.CardGetRequest()
            {
                card_id = wxConfig.MemberCardTemplateID,
                code = request.Code
            });

            if (opRes.Code != OPService.WeixinCard.ContractModel.CodeEnum.Success)
            {
                res.Code = (int)opRes.Code;
                res.Message = opRes.Message;
                return res;
            }

            if (opRes.Data == null)
            {
                return res;
            }

            var opData = opRes.Data;
            string mobile = "";
            List<Entity.WinXin.WxMemberOpenCardField> wxOpenCardFieldList = new List<Entity.WinXin.WxMemberOpenCardField>();
            if (opData.user_information != null && opData.user_information.common_field_list?.Count > 0)
            {
                foreach (var item in opData.user_information.common_field_list)
                {
                    if (item.name.Equals("USER_FORM_FLAG_MOBILE"))
                    {
                        var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
                        if (projectConfig == null)
                        {
                            mobile = MobileUtility.FormatInternationalPhoneNumber(item.value);
                        }
                        else
                        {
                            var user = await userRepo.GetAsync(t => t.Mobile == item.value && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted);
                            if (user != null)
                            {
                                //如果根据手机号能找到用户，表示是历史用户，我们不作国际手机号的特殊处理
                                mobile = item.value;
                            }
                            else
                            {
                                //如果没有找到用户，则表示是新用户，我们可以做国际手机号的特殊处理
                                mobile = MobileUtility.FormatInternationalPhoneNumber(item.value);
                            }
                        }
                    }
                    wxOpenCardFieldList.Add(new Entity.WinXin.WxMemberOpenCardField()
                    {
                        Name = item.name,
                        Value = item.value
                    });
                }
            }
            if (string.IsNullOrWhiteSpace(mobile))
            {
                res.Code = CodeEnum.UserMobileNotExist.GetValue();
                res.Message = CodeEnum.UserMobileNotExist.GetDesc();
                return res;
            }

            //清除旧关联关系
            var wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.MallID == request.MallID
                          && t.MiniOpenID == request.OpenID
                          && t.WxCode == request.Code
                          && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                          && t.Mobile == mobile
                          && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

            if (wxMemberUserSNSInfo == null)
            {
                await wxMemberUserSNSInfoRepo.UpdateManyAsync(t => t.MallID == request.MallID
                && t.MiniOpenID == request.OpenID
                && t.WxCode == request.Code
                && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                && t.Status == Status.Normal,
                WxMemberUserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.W1);

                 wxMemberUserSNSInfo = new Entity.WinXin.WxMemberUserSNSInfo()
                {
                    MallID = request.MallID,
                    GroupID = wxConfig.GroupID,
                    UserBusinessID = wxConfig.UserBusinessID,
                    MiniOpenID = request.OpenID,
                    WxCode = request.Code,
                    MemberCardTemplateID = wxConfig.MemberCardTemplateID,
                    WxUserCardStatus = opData.user_card_status,
                    NickName = opData.nickname,
                    Avatar = opData.head_image_url,
                    AppID = request.AppID,
                    Mobile = mobile,
                    OpenCardFieldList = wxOpenCardFieldList
                };

                //绑定微信会员卡与商场会员卡关系
                //await BindWxMemberSNSInfo(request.MallID, request.OpenID, wxMemberUserSNSInfo);
                await wxMemberUserSNSInfoRepo.InsertAsync(wxMemberUserSNSInfo, WriteConcern.Acknowledged);
            }
            else
            {
                wxMemberUserSNSInfo.WxUserCardStatus = opData.user_card_status;
                wxMemberUserSNSInfo.NickName = opData.nickname;
                wxMemberUserSNSInfo.Avatar = opData.head_image_url;
                wxMemberUserSNSInfo.OpenCardFieldList = wxOpenCardFieldList;

                await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == wxMemberUserSNSInfo.ID,
                    WxMemberUserSNSInfoRepo.Update
                    .Set(t => t.WxUserCardStatus, opData.user_card_status)
                    .Set(t => t.NickName, opData.nickname)
                    .Set(t => t.Avatar, opData.head_image_url)
                    .Set(t => t.OpenCardFieldList, wxOpenCardFieldList)
                    .Set(t => t.UpdateTime, DateTime.Now));
            }

            // 入会有礼任务：仅授权通知落表；判重后新增或失败重激活（已发放则查 Log 跳过）
            await SaveOrReactivateJoinRewardTaskAsync(request, wxConfig, mobile, wxMemberUserSNSInfo.UserID);

            var wxOpenidAndMimi = await wxOpenidAndMimiRepo.GetAsync(t => t.MallID == request.MallID && t.MiniOpenID == request.OpenID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (wxOpenidAndMimi == null)
            {
                return res;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.OauthID == wxOpenidAndMimi.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
            if (userSnsInfo == null)
            {
                return res;
            }

            //查询到用户后绑定关系
            await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == wxMemberUserSNSInfo.ID,
                WxMemberUserSNSInfoRepo.Update.Set(t => t.UserID, userSnsInfo.UserID)
                .Set(t => t.UpdateTime, DateTime.Now));

            // 与 SNS UserID 绑定同一时机，回填该手机号下所有 UserID=0 的入会有礼任务
            await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID,mobile, userSnsInfo.UserID);

            //同步第三方应用
            await mallCardSNSTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask() { UserID = userSnsInfo.UserID, Act = 1, MallID = request.MallID, OpenID = request.OpenID });

            return res;
        }

        /// <summary>
        /// 微信小白盒-支付完成页半屏拉新
        /// 接收微信 [会员卡激活事件通知]（MEMBERCARD.ACTIVATE_CARD），完成用户注册+开卡
        /// 与 WxMemberOpenCardNotify 区别：用户可能是完全新用户，需调 PostMallCard 创建用户+开卡
        /// 入会有礼任务不在本方法落表（由后续授权通知 UserOpenCardNotify 处理）
        /// </summary>
        public static async Task<ResponseModel> ScanBoxMemberCardActivate(WxUserCardOpenCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();

            var response = await WxMemberCardBusiness.GetWxMemberCardConfig(request.MallID);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }
            var wxConfig = response.Data;
            if (wxConfig == null || !wxConfig.IsOpen || string.IsNullOrEmpty(wxConfig.MemberCardTemplateID))
            {
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(request.MallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成（集团配置）";
                return res;
            }

            string key = string.Format("{0}{1}{2}", request.MallID, request.OpenID, request.Code);
            var isExisKey = await UniqueIndexCache.Instance.Exist(9, key);
            if (isExisKey)
            {
                res.Code = CodeEnum.TooFrequentSubmit.GetValue();
                res.Message = CodeEnum.TooFrequentSubmit.GetDesc();
                return res;
            }

            var opRes = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardGetAsync(new OPService.WeixinCard.ContractModel.Requests.CardGetRequest()
            {
                card_id = wxConfig.MemberCardTemplateID,
                code = request.Code
            });

            if (opRes.Code != OPService.WeixinCard.ContractModel.CodeEnum.Success)
            {
                res.Code = (int)opRes.Code;
                res.Message = opRes.Message;
                return res;
            }

            if (opRes.Data == null)
            {
                return res;
            }

            var opData = opRes.Data;
            var mobile = "";
            User hasUser = null;
            List<Entity.WinXin.WxMemberOpenCardField> wxOpenCardFieldList = new List<Entity.WinXin.WxMemberOpenCardField>();
            if (opData.user_information != null && opData.user_information.common_field_list?.Count > 0)
            {
                foreach (var item in opData.user_information.common_field_list)
                {
                    if (item.name.Equals("USER_FORM_FLAG_MOBILE"))
                    {
                        hasUser = await userRepo.GetAsync(t => t.Mobile == item.value && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);

                        if (hasUser != null)
                        {
                            mobile = item.value;
                        }
                        else
                        {
                            mobile = MobileUtility.FormatInternationalPhoneNumber(item.value);
                        }
                    }
                    wxOpenCardFieldList.Add(new Entity.WinXin.WxMemberOpenCardField()
                    {
                        Name = item.name,
                        Value = item.value
                    });
                }
            }
            if (string.IsNullOrWhiteSpace(mobile))
            {
                res.Code = CodeEnum.UserMobileNotExist.GetValue();
                res.Message = CodeEnum.UserMobileNotExist.GetDesc();
                return res;
            }

            if (hasUser != null && hasUser.Status == Status.Freezed)
            {
                res.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                res.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return res;
            }

            var wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.MallID == request.MallID
                        && t.MiniOpenID == request.OpenID
                        && t.WxCode == request.Code
                        && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                        && t.Mobile == mobile
                        && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

            if (wxMemberUserSNSInfo == null)
            {

                await wxMemberUserSNSInfoRepo.UpdateManyAsync(t => t.MallID == request.MallID
                && t.MiniOpenID == request.OpenID
                && t.WxCode == request.Code
                && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                && t.Status == Status.Normal,
                WxMemberUserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.W1);

                wxMemberUserSNSInfo = new Entity.WinXin.WxMemberUserSNSInfo()
                {
                    MallID = request.MallID,
                    Mobile = mobile,
                    GroupID = wxConfig.GroupID,
                    UserBusinessID = wxConfig.UserBusinessID,
                    MiniOpenID = request.OpenID,
                    WxCode = request.Code,
                    MemberCardTemplateID = wxConfig.MemberCardTemplateID,
                    WxUserCardStatus = opData.user_card_status,
                    NickName = opData.nickname,
                    Avatar = opData.head_image_url,
                    OpenCardFieldList = wxOpenCardFieldList,
                    AppID = request.AppID,
                    NeedCardConfirm = true
                };
                await wxMemberUserSNSInfoRepo.InsertAsync(wxMemberUserSNSInfo, WriteConcern.Acknowledged);
            }
            else
            {
                await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == wxMemberUserSNSInfo.ID,
                WxMemberUserSNSInfoRepo.Update.Set(t => t.NeedCardConfirm, true)
                .Set(t => t.WxUserCardStatus, opData.user_card_status)
                .Set(t => t.NickName, opData.nickname)
                .Set(t => t.Avatar, opData.head_image_url)
                .Set(t => t.OpenCardFieldList, wxOpenCardFieldList)
                .Set(t => t.UpdateTime, DateTime.Now));
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mallCard = await userContext.GetMallCard(request.MallID, hasUser == null ? 0 : hasUser.ID, mobile: mobile, isrealBonus: true);
            if (mallCard != null)
            {
                await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == wxMemberUserSNSInfo.ID,
                    WxMemberUserSNSInfoRepo.Update.Set(t => t.UserID, mallCard.UID)
                    .Set(t => t.UpdateTime, DateTime.Now));
                await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mobile, mallCard.UID);

                await mallCardSNSTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask() { UserID = mallCard.UID, Act = 2, MallID = request.MallID, OpenID = request.OpenID });
                return res;
            }

            var mallCardResponse = await MallCardService.PostMallCard(new MallCardPostRequestV2
            {
                MallCardPostCModel = new MallCardPostCModel
                {
                    MallID = request.MallID,
                    Mobile = mobile,
                    UID = 0,
                    ID = 0,
                    AppID = "",
                    OauthID = "",
                    MiniAppID = request.AppID,
                    MiniOpenID = request.OpenID,
                    SNSType = SNSType.WeiXin,
                    DataSource = DataSource.Weixin,
                    BusinessSourceID = 10007,
                    BusinessSourceData = "微信小白盒拉新",
                },
                ModifySource = 3
            });
            var allowSuccessCodes = new List<int>
            {
                CodeEnum.Success.GetValue(),
                CodeEnum.MallCardOpenProcessing.GetValue(),
                CodeEnum.UserIsMember.GetValue()
            };
            if (allowSuccessCodes.Contains(mallCardResponse.Code))
            {
                hasUser = await userRepo.GetAsync(t => t.Mobile == mobile && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);

                if (hasUser == null)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }

                await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == wxMemberUserSNSInfo.ID,
                    WxMemberUserSNSInfoRepo.Update.Set(t => t.UserID, hasUser.ID)
                    .Set(t => t.UpdateTime, DateTime.Now));
               
                await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mobile, hasUser.ID);

                await mallCardSNSTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask() { UserID = hasUser.ID, Act = 2, MallID = request.MallID, OpenID = request.OpenID });
            }
            else
            {
                res.Code = mallCardResponse.Code;
                res.Message = mallCardResponse.Message;
            }

            return res;
        }

        /// <summary>
        /// 微信会员卡变化通知
        /// </summary>
        public static async Task<ResponseModel> WxMemberConfigNotify(WxMemberConfigNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.IDList == null || request.IDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            return await WxMemberCardBusiness.WxMemberConfigNotify(request);
        }

        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        public static async Task<GetWxMemberBusConfigResponse> GetWxMemberBusConfig(GetWxMemberBusConfigRequest request)
        {
            GetWxMemberBusConfigResponse res = new GetWxMemberBusConfigResponse();
            if (request == null || request.MallID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var wxMemberBusConfig = await wxMemberBusConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Status.Normal);

            if (wxMemberBusConfig == null)
            {
                wxMemberBusConfig = new WxMemberBusConfig();
                wxMemberBusConfig.MallID = request.MallID;
            }

            if (string.IsNullOrEmpty(wxMemberBusConfig.BonusRemindPopupPhoto))
            {
                wxMemberBusConfig.BonusRemindPopupPhoto = "sp_mall/75/a6/d0/4c-2a15-4b77-9f65-89f7f4eb8118.png";
            }
            res.Data = ModelConverter.ConvertObject<Entity.WinXin.WxMemberBusConfig, WxMemberBusConfigModel>(wxMemberBusConfig);

            return res;
        }

        /// <summary>
        /// 授权通知落入会有礼任务：不存在则新增；已存在且失败则重激活
        /// </summary>
        private static async Task<WxWhiteBoxJoinRewardPendingTask> SaveOrReactivateJoinRewardTaskAsync(
            WxUserCardOpenCardNotifyRequest request,
            WxMemberCardConfigModel wxConfig,
            string mobile,
            long userID)
        {
            if (string.IsNullOrEmpty(request.ActivityId)
                || request.RewardPoints <= 0
                || string.IsNullOrEmpty(mobile))
            {
                return null;
            }

            var alreadyGranted = await wxWhiteBoxJoinRewardPendingTaskLogRepo.ExistsByDedupKeyAsync(
                wxConfig.GroupID,
                wxConfig.UserBusinessID,
                mobile,
                request.ActivityId);
            if (alreadyGranted)
            {
                return null;
            }

            var existTask = await wxWhiteBoxJoinRewardPendingTaskRepo.GetByDedupKeyAsync(
                wxConfig.GroupID,
                wxConfig.UserBusinessID,
                mobile,
                request.ActivityId);

            if (existTask == null)
            {
                existTask = new Entity.Task.WxWhiteBoxJoinRewardPendingTask()
                {
                    MallID = request.MallID,
                    GroupID = wxConfig.GroupID,
                    UserBusinessID = wxConfig.UserBusinessID,
                    MiniOpenID = request.OpenID,
                    WxCode = request.Code,
                    MemberCardTemplateID = wxConfig.MemberCardTemplateID,
                    Mobile = mobile,
                    UserID = userID,
                    ActivityID = request.ActivityId,
                    RewardPoints = request.RewardPoints
                };
                await wxWhiteBoxJoinRewardPendingTaskRepo.InsertAsync(existTask, WriteConcern.Acknowledged);
                return existTask;
            }

            if (existTask.ProcessState == ProcessState.Fail)
            {
                await wxWhiteBoxJoinRewardPendingTaskRepo.ReactivateFailedAsync(existTask.ID);
                if (userID > 0)
                {
                    await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mobile, userID);
                    existTask.UserID = userID;
                }
                existTask.ProcessState = ProcessState.NotProcess;
            }
            return existTask;
        }
    }
}
