using Mc.ClientUser.Entity;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.OPService.WeixinCard.ContractModel.Requests;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public class WeixinObserver : Observer
    {
        #region 仓储
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static WxMemberUserSNSInfoRepo wxMemberUserSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberUserSNSInfoRepo>();
            }
        }
        private static WxWhiteBoxJoinRewardPendingTaskRepo wxWhiteBoxJoinRewardPendingTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxWhiteBoxJoinRewardPendingTaskRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static WXOpenidAndMimiRepo wxOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static WxMemberCardConfigRepo wxMemberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberCardConfigRepo>();
            }
        }
        private static WxMemberJoinMallConfigRepo wxMemberJoinMallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WxMemberJoinMallConfigRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        #endregion
        public override async Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            DateTime curTime = DateTime.Now;

            //微信会员信息记录
            var wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.WxCode == request.AliCardID && t.MemberCardTemplateID == request.CardID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (wxMemberUserSNSInfo == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "微信会员卡用户开卡信息不存在";
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == wxMemberUserSNSInfo.MallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(wxMemberUserSNSInfo.MallID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "会员池配置不存在";
                return res;
            }
            //    var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(wxMemberUserSNSInfo.SourceMallID));
            //if (projectConfig == null)
            //{
            //    res.Code = 0;
            //    res.Message = "商场基础配置未完成—projectConfig不存在";
            //    return res;
            //}

            var mallIDList = userBusinessPool.IDList;

            await wxMemberUserSNSInfoRepo.UpdateManyAsync(t => t.WxCode == request.AliCardID
           && t.MemberCardTemplateID == request.CardID
           && t.Status == Mall.Enum.Status.Normal,
           WxMemberUserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
           .Set(t => t.UpdateTime, curTime));

            await mallCardSNSRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
            && t.RefID == request.AliCardID
            && t.Status == Mall.Enum.Status.Normal
            && t.SNSType == Mall.Enum.SNSType.WeiXin,
            MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                        .Set(t => t.UpdateTime, curTime));

            //var userSnsInfoList = await userSNSInfoRepo.GetListAsync(t => mallIDList.Contains(t.MallID)
            //&& t.UserID == wxMemberUserSNSInfo.UserID
            //&& t.SNSEnum == SNSType.WeiXin
            //&& t.Status == Status.Normal);

            //if (userSnsInfoList?.Count > 0)
            //{
            //    await userSNSInfoRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
            //       && t.UserID == wxMemberUserSNSInfo.UserID
            //       && t.SNSEnum == Mall.Enum.SNSType.WeiXin
            //       && t.Status == Mall.Enum.Status.Normal,
            //       UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
            //       .Set(t => t.UpdateTime, curTime));

            //    var wxOpenIDList = userSnsInfoList.Select(t => t.OauthID).ToList();

            //    await wxOpenidAndMimiRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
            //        && wxOpenIDList.Contains(t.OpenID)
            //        && t.Status == Mall.Enum.Status.Normal,
            //        WXOpenidAndMimiRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
            //        .Set(t => t.UpdateTime, curTime));
            //}

            return res;
        }

        public override async Task<ResponseModel> GetUserCard(GetUserCardRequest request)
        {
            //throw new NotImplementedException();
            ResponseModel res = new ResponseModel();
            return res;
        }

        public override async Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();

            var response = await GetWxMemberCardConfig(request.MallID);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }

            if (response.Data == null)
            {
                return res;
            }

            if (!response.Data.IsOpen)
            {
                return res;
            }

            var wxConfig = response.Data;

            var mallCardSns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.WeiXin, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (request.Act == 2 && mallCardSns == null)
            {
                request.Act = 1;
            }
            //新增
            if (request.Act == 1)
            {
                var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCard == null)
                {
                    return res;
                }

                var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ID == mallCard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);
                if (memberCardConfig == null)
                {
                    return res;
                }

                var userSNSInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.WeiXin, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
               /* if (userSNSInfo == null)
                {
                    return res;
                }*/

                //查询用户是否有微信会员卡开卡记录（已绑定用户）
                var wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.GroupID == wxConfig.GroupID
                && t.UserBusinessID == wxConfig.UserBusinessID
                && t.UserID == request.UserID
                && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

                if (wxMemberUserSNSInfo == null)
                {
                    //不存在记录根据手机号查询开卡信息
                    wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.GroupID == wxConfig.GroupID
                   && t.UserBusinessID == wxConfig.UserBusinessID
                   && t.Mobile == mallCard.Mobile
                   && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                   && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

                    if (wxMemberUserSNSInfo == null && !string.IsNullOrEmpty(request.OpenID))
                    {
                        wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(t => t.GroupID == wxConfig.GroupID
                            && t.UserBusinessID == wxConfig.UserBusinessID
                            && t.MiniOpenID == request.OpenID
                            && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                            && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    }

                    if (wxMemberUserSNSInfo == null)
                    {
                        return res;
                    }

                    await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t => t.ID == wxMemberUserSNSInfo.ID, WxMemberUserSNSInfoRepo.Update.Set(t => t.UserID, request.UserID).Set(t => t.UpdateTime, DateTime.Now));
                    //  await wxMemberUserSNSInfoRepo.UpdateManyAsync(t => t.GroupID == wxConfig.GroupID
                    //&& t.UserBusinessID == wxConfig.UserBusinessID
                    //&& t.Mobile == mallCard.Mobile
                    //&& t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                    //&& t.UserID == 0
                    //&& t.Status == Status.Normal,
                    // WxMemberUserSNSInfoRepo.Update.Set(t => t.UserID, request.UserID).Set(t => t.UpdateTime, DateTime.Now));

                    // 与 SNS UserID 绑定同一时机，回填入会有礼任务 UserID
                    await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mallCard.Mobile, request.UserID);
                }
                else
                {
                    // 已绑定 SNS 时仍尝试回填任务（覆盖授权先到、开卡后到的场景）
                    await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mallCard.Mobile, request.UserID);
                }

                //用户存在卡关系&&卡号不一致需要删除卡关系
                if (mallCardSns != null && mallCardSns.RefID != wxMemberUserSNSInfo.WxCode)
                {
                    await mallCardSNSRepo.UpdateManyAsync(t => t.MallID == mallCardSns.MallID
                    && t.RefID == mallCardSns.RefID
                    && t.Status == Status.Normal
                    && t.SNSType == SNSType.WeiXin,
                    MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                    .Set(t => t.UpdateTime, DateTime.Now));

                    //置空查询到的会员卡关系
                    mallCardSns = null;
                }
                //存在MallCardSNS,但是openid未绑定时
                if (mallCardSns != null && string.IsNullOrEmpty(mallCardSns.OpenID) && userSNSInfo!=null )
                {
                    await mallCardSNSRepo.UpdateOneAsync(t => t.ID == mallCardSns.ID ,
                    MallCardSNSRepo.Update.Set(t => t.OpenID, userSNSInfo.OauthID)
                    .Set(t => t.UpdateTime, DateTime.Now));
                }

                //创建会员卡关系
                if (mallCardSns == null)
                {
                    mallCardSns = new MallCardSNS()
                    {
                        MallID = request.MallID,
                        SNSType = Mall.Enum.SNSType.WeiXin,
                        UserID = request.UserID,
                        RefID = wxMemberUserSNSInfo.WxCode,
                        OpenID = userSNSInfo != null ? userSNSInfo.OauthID : ""
                    };

                    await mallCardSNSRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.WeiXin);
                    await mallCardSNSRepo.InsertAsync(mallCardSns);

                    //sns开卡事件推送
                    try
                    {
                        var mqmallcardsns = new MQMallCardSNS()
                        {
                            MallID = request.MallID,
                            CardNo = mallCard.CardNo,
                            CardTitle = mallCard.CardTitle,
                            CardTypeID = mallCard.CardTypeID.HasValue ? mallCard.CardTypeID.Value : 0,
                            CreateTime = DateTime.Now,
                            RefID = mallCardSns.RefID,
                            SNSType = Mall.Enum.SNSType.WeiXin,
                            UserID = mallCard.UID,
                            ID = mallCardSns.ID
                        };

                        MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqmallcardsns), "usertopic.mallcardsns." + mqmallcardsns.MallID, "usertopic");
                    }
                    catch (Exception ex)
                    {

                    }
                }

                #region 会员信息变更

                var cardUpdateRequest = new OPService.WeixinCard.ContractModel.Requests.CardUpdateRequest()
                {
                    card_id = wxConfig.MemberCardTemplateID,
                    code = mallCardSns.RefID,
                    membership_number = mallCard.CardNo,
                    level = memberCardConfig.Title
                };

                if (wxConfig.CardBackgroundConfigList?.Count > 0)
                {
                    var backgroundImage = wxConfig.CardBackgroundConfigList.FirstOrDefault(t => t.Level == memberCardConfig.CardLevel)?.WxBackgroundImage;
                    if (!string.IsNullOrEmpty(backgroundImage))
                    {
                        cardUpdateRequest.background_picture_url = backgroundImage;
                    }
                }

                await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardUpdateAsync(cardUpdateRequest);

                #endregion

                #region 会员权益变更-积分

                await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardRightsUpdateAsync(new OPService.WeixinCard.ContractModel.Requests.CardRightsUpdateRequest()
                {
                    card_id = wxConfig.MemberCardTemplateID,
                    code = mallCardSns.RefID,
                    before_bonus_value = (int)mallCard.Bonus,
                    bonus_value = (int)mallCard.Bonus,
                    add_bonus_value = (int)request.Bonus
                });

                #endregion

                // 会员开通结果同步（仅小白盒场景，NeedCardConfirm由ScanBoxMemberCardActivate写入）
                if (wxMemberUserSNSInfo.NeedCardConfirm)
                {
                    try
                    {
                        var confirmState = mallCard.BusinessSourceID == 10007
                               ? "CREATE_CARD_SUCCESS"
                               : "CREATE_CARD_ALREADY_EXISTS";
                        await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardConfirmAsync(
                            new CardConfirmRequest
                            {
                                card_id = wxConfig.MemberCardTemplateID,
                                code = mallCardSns.RefID,
                                user_card_confirm_state = confirmState
                            });
                        await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(
                            t => t.ID == wxMemberUserSNSInfo.ID,
                            WxMemberUserSNSInfoRepo.Update.Set(t => t.NeedCardConfirm, false)
                                .Set(t => t.UpdateTime, DateTime.Now));
                    }
                    catch
                    {
                        // 失败保留NeedCardConfirm=true，由后续TSP Act=2重试
                    }
                }
            }
            //修改
            else if (request.Act == 2)
            {
                var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallCard == null || !mallCard.CardTypeID.HasValue)
                {
                    return res;
                }

                var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.ID == mallCard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);
                if (memberCardConfig == null)
                {
                    return res;
                }

                if (request.Bonus != 0)
                {
                    #region 会员权益变更-积分

                    await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardRightsUpdateAsync(new OPService.WeixinCard.ContractModel.Requests.CardRightsUpdateRequest()
                    {
                        card_id = wxConfig.MemberCardTemplateID,
                        code = mallCardSns.RefID,
                        before_bonus_value = (int)mallCard.Bonus,
                        bonus_value = (int)mallCard.Bonus,
                        add_bonus_value = (int)request.Bonus
                    });

                    #endregion
                }
                else
                {
                    #region 会员信息变更

                    var cardUpdateRequest = new OPService.WeixinCard.ContractModel.Requests.CardUpdateRequest()
                    {
                        card_id = wxConfig.MemberCardTemplateID,
                        code = mallCardSns.RefID,
                        membership_number = mallCard.CardNo,
                        level = memberCardConfig.Title
                    };

                    if (wxConfig.CardBackgroundConfigList?.Count > 0)
                    {
                        var backgroundImage = wxConfig.CardBackgroundConfigList.FirstOrDefault(t => t.Level == memberCardConfig.CardLevel)?.WxBackgroundImage;
                        if (!string.IsNullOrEmpty(backgroundImage))
                        {
                            cardUpdateRequest.background_picture_url = backgroundImage;
                        }
                    }

                    await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardUpdateAsync(cardUpdateRequest);

                    #endregion
                }

                await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mallCard.Mobile, request.UserID);

                // 会员开通结果同步（仅小白盒场景，NeedCardConfirm由ScanBoxMemberCardActivate写入）
                var wxMemberUserSNSInfo = await wxMemberUserSNSInfoRepo.GetAsync(
                    t => t.GroupID == wxConfig.GroupID
                    && t.UserBusinessID == wxConfig.UserBusinessID
                    && t.UserID == request.UserID
                    && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                    && t.Status == Status.Normal,
                    readPreference: ReadPreference.PrimaryPreferred);

                if (wxMemberUserSNSInfo != null && wxMemberUserSNSInfo.NeedCardConfirm)
                {
                    try
                    {
                        var confirmState = mallCard.BusinessSourceID == 10007
                               ? "CREATE_CARD_SUCCESS"
                               : "CREATE_CARD_ALREADY_EXISTS";
                        await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardConfirmAsync(
                            new CardConfirmRequest
                            {
                                card_id = wxConfig.MemberCardTemplateID,
                                code = mallCardSns.RefID,
                                user_card_confirm_state = confirmState
                            });
                        await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(
                            t => t.ID == wxMemberUserSNSInfo.ID,
                            WxMemberUserSNSInfoRepo.Update.Set(t => t.NeedCardConfirm, false)
                                .Set(t => t.UpdateTime, DateTime.Now));
                    }
                    catch
                    {
                        // 失败保留NeedCardConfirm=true，由后续重试
                    }
                }
            }
            //删除
            else if (request.Act == 3)
            {
                var result = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardDeleteAsync(new OPService.WeixinCard.ContractModel.Requests.CardDeleteRequest()
                {
                    card_id = wxConfig.MemberCardTemplateID,
                    code = mallCardSns.RefID
                });

                if (result.Code != OPService.WeixinCard.ContractModel.CodeEnum.Success)
                {
                    res.Code = (int)result.Code;
                    res.Message = result.Message;
                }

                //删除微信会员卡用户开卡信息记录
                await wxMemberUserSNSInfoRepo.UpdateManyAsync(t => t.WxCode == mallCardSns.RefID
                && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
                && t.Status == Status.Normal,
                WxMemberUserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));

                var mallIDList = new List<long>() { request.MallID };
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.ID == wxConfig.UserBusinessID && t.Status == Status.Normal);
                if (userBusinessPool?.IDList.Count > 0)
                {
                    mallIDList = userBusinessPool.IDList;
                }

                await mallCardSNSRepo.UpdateManyAsync(t => mallIDList.Contains(t.MallID)
                && t.RefID == mallCardSns.RefID
                && t.Status == Mall.Enum.Status.Normal
                && t.SNSType == Mall.Enum.SNSType.WeiXin,
                MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                            .Set(t => t.UpdateTime, DateTime.Now));
            }
            return res;
        }

        public override async Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
        {
            //throw new NotImplementedException();
        }

        public override async Task OpenCardin(OpenCardInNotifyRequest request)
        {
            //throw new NotImplementedException();
            return;
        }

        public override async Task MemberBenefit(AliPayMemberBenefitRequest request)
        {
            //throw new NotImplementedException();
            return;
        }

        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private static async Task<ResponseModel<Entity.WinXin.WxMemberCardConfig>> GetWxMemberCardConfig(long mallID)
        {
            var res = new ResponseModel<Entity.WinXin.WxMemberCardConfig>();

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                return res;
            }
            //会员池
            var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
            {
                return res;
            }

            var wxConfigList = await wxMemberCardConfigRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.UserBusinessID == userBusinessPool.ID && t.Status == Status.Normal);
            if (wxConfigList == null || wxConfigList.Count == 0)
            {
                return res;
            }

            //微信会员卡集团配置
            var wxGroupConfig = wxConfigList.FirstOrDefault(t => t.IsOpen && t.Type == 2);
            if (wxGroupConfig != null)
            {
                //配置与商场关系，商场未开启功能直接返回
                var joinMallConfig = await wxMemberJoinMallConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (joinMallConfig == null || !joinMallConfig.IsOpen)
                {
                    return res;
                }

                wxGroupConfig.MallID = mallID;
                res.Data = wxGroupConfig;
                return res;
            }
            else
            {
                //微信会员卡商场配置
                var wxConfig = wxConfigList.FirstOrDefault(t => t.IsOpen && t.Type == 1 && t.MallID == mallID);
                if (wxConfig == null)
                {
                    return res;
                }

                res.Data = wxConfig;
            }

            return res;
        }
    }
}
