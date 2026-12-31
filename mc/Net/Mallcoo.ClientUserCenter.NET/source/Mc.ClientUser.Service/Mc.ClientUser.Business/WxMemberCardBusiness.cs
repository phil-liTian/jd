
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Cache;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;
using System.Collections.Concurrent;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 微信会员卡
    /// </summary>
    public class WxMemberCardBusiness
    {
        #region 仓储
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
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }

        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static WXOpenidAndMimiRepo wxOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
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
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 微信会员卡配置缓存过期时间配置
        /// </summary>
        private static ConcurrentDictionary<long, DateTime> wxMemberConfigOutTimeDict = new ConcurrentDictionary<long, DateTime>();
        /// <summary>
        /// 微信会员卡配置，每10分钟更新一次
        /// </summary>
        private static ConcurrentDictionary<long, WxMemberCardConfigModel> wxMemberConfigDict = new ConcurrentDictionary<long, WxMemberCardConfigModel>();

        /// <summary>
        /// 用户协议缓存修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="model"></param>
        private static void updAgreementConfigDict(long mallID, WxMemberCardConfigModel model)
        {
            if (wxMemberConfigOutTimeDict.ContainsKey(mallID))
            {
                wxMemberConfigOutTimeDict.TryRemove(mallID, out _);
            }

            if (wxMemberConfigDict.ContainsKey(mallID))
            {
                wxMemberConfigDict.TryRemove(mallID, out _);
            }

            wxMemberConfigOutTimeDict.TryAdd(mallID, DateTime.Now.AddMinutes(10));
            wxMemberConfigDict.TryAdd(mallID, model);
        }


        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<WxMemberCardConfigModel>> GetWxMemberCardConfig(long mallID)
        {
            var res = new ResponseModel<WxMemberCardConfigModel>();
            //if (wxMemberConfigOutTimeDict.ContainsKey(mallID)
            //    && wxMemberConfigOutTimeDict[mallID] > DateTime.Now
            //    && wxMemberConfigDict.ContainsKey(mallID))
            //{
            //    res.Data = wxMemberConfigDict[mallID];
            //    return res;
            //}

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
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
                res.Data = ModelConverter.ConvertObject<Entity.WinXin.WxMemberCardConfig, WxMemberCardConfigModel>(wxGroupConfig);
                //updAgreementConfigDict(mallID,res.Data);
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

                res.Data = ModelConverter.ConvertObject<Entity.WinXin.WxMemberCardConfig, WxMemberCardConfigModel>(wxConfig);
                //updAgreementConfigDict(mallID,res.Data);
            }

            return res;
        }

        /// <summary>
        /// 获取微信会员卡配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<bool> CheckWxMemberCardConfigIsOpen(long mallID)
        {
            var response = await GetWxMemberCardConfig(mallID);
            if (response.Code != CodeEnum.Success.GetValue())
            {
                return false;
            }

            if (response.Data == null)
            {
                return false;
            }

            return response.Data.IsOpen;
        }

        /// <summary>
        /// 微信会员卡变化通知
        /// </summary>
        /// <param name="memberCardConfigID"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> WxMemberConfigNotify(WxMemberConfigNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var wxConfigList = await wxMemberCardConfigRepo.GetListAsync(t => request.IDList.Contains(t.ID) && t.IsOpen && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (wxConfigList == null || wxConfigList.Count == 0)
            {
                return res;
            }

            foreach (var item in wxConfigList)
            {
                var act = request.Act;
                if (string.IsNullOrWhiteSpace(item.MemberCardTemplateID))
                {
                    act = 1;
                }

                //创建
                if (act == 1)
                {
                    var cardTemplateCreateRequest = new OPService.WeixinCard.ContractModel.Requests.CardTemplateCreateRequest()
                    {
                        brand = new OPService.WeixinCard.ContractModel.Domain.CardTemplateBrand()
                        {
                            brand_id = item.BrandID,
                            display_name = item.BrandName,
                        }
                    };

                    await SetCardTemplateMainDto(item, cardTemplateCreateRequest);

                    //TODO 调用Ops接口创建微信卡模板
                    var cardTemplateRes = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardTemplateCreateAsync(cardTemplateCreateRequest);
                    if (cardTemplateRes.Code != OPService.WeixinCard.ContractModel.CodeEnum.Success)
                    {
                        res.Code = (int)cardTemplateRes.Code;
                        res.Message = cardTemplateRes.Message;
                        return res;
                    }

                    if (cardTemplateRes.Data == null)
                    {
                        res.Code = (int)CodeEnum.Fail.GetValue();
                        res.Message = "微信会员卡返回数据异常";
                        return res;
                    }

                    var wxCardTemplateID = cardTemplateRes.Data.card_id;
                    await wxMemberCardConfigRepo.FindOneAndUpdateAsync(t => t.ID == item.ID, WxMemberCardConfigRepo.Update.Set(t => t.MemberCardTemplateID, wxCardTemplateID).Set(t => t.UpdateTime, DateTime.Now));

                    #region 转换小程序Path地址

                    var bonusJumpPath = string.Empty;
                    var bonusSupportPath = string.Empty;
                    var memberPricePath = string.Empty;

                    var dict = await GetWxMemberConfigLiteAppPath(item);
                    if (dict?.Count > 0)
                    {
                        if (dict.ContainsKey("bonusJumpPath"))
                        {
                            bonusJumpPath = string.Format("pages/index/index?scene={0}", System.Web.HttpUtility.UrlEncode(dict["bonusJumpPath"]));
                        }

                        if (dict.ContainsKey("bonusSupportPath"))
                        {
                            bonusSupportPath = string.Format("pages/index/index?scene={0}", System.Web.HttpUtility.UrlEncode(dict["bonusSupportPath"]));
                        }

                        if (dict.ContainsKey("memberPricePath"))
                        {
                            memberPricePath = string.Format("pages/index/index?scene={0}", System.Web.HttpUtility.UrlEncode(dict["memberPricePath"]));
                        }
                    }
                    #endregion

                    var rightsRequest = new OPService.WeixinCard.ContractModel.Requests.CardTemplateRightsUpdateRequest()
                    {
                        card_id = wxCardTemplateID,
                        show_bonus = item.IsShowBonus,
                        show_favor = item.IsShowPromotion,
                    };

                    if (rightsRequest.show_bonus)
                    {
                        rightsRequest.bonus = new OPService.WeixinCard.ContractModel.Domain.CardTemplateRightsBonus()
                        {
                            init_bonus = 0,
                            bonus_value_word = item.BonusTitle,
                            bonus_jump_appid = item.BonusRedirectMiniAppID,
                            bonus_jump_word = item.BonusRedirectDesc,
                            bonus_jump_path = bonusJumpPath,
                            bonus_cost_word = item.BonusExchangeDesc,
                            bonus_support_appid = item.BonusExchangeMiniAppID,
                            bonus_support_path = bonusSupportPath
                        };
                    }

                    if (rightsRequest.show_favor)
                    {
                        rightsRequest.favor = new OPService.WeixinCard.ContractModel.Domain.CardTemplateRightsFavor()
                        {
                            //show_coupon = true,
                            member_price_word = item.PromotionDesc,
                            member_price_appid = item.PromotionMiniAppID,
                            member_price_path = memberPricePath,
                            member_price_title = item.PromotionTitle == 1 ? "MEMBER_ACTIVITY" : "MEMBER_PRICE",
                            favor_module_title = item.PromotionName == 1 ? "FAVOR" : "VIP"
                        };
                    }

                    //TODO 调用Ops权益设置接口
                    var rightsRes = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardTemplateRightsUpdateAsync(rightsRequest);
                }
                //修改
                else if (act == 2)
                {
                    var cardTemplateUpdateRequest = new OPService.WeixinCard.ContractModel.Requests.CardTemplateUpdateRequest()
                    {
                        card_id = item.MemberCardTemplateID,
                    };

                    await SetCardTemplateMainDto(item, cardTemplateUpdateRequest);
                    //TODO 调用Ops接口修改微信卡模板
                    var cardTemplateRes = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardTemplateUpdateAsync(cardTemplateUpdateRequest);
                    if (cardTemplateRes.Code != OPService.WeixinCard.ContractModel.CodeEnum.Success)
                    {
                        res.Code = (int)cardTemplateRes.Code;
                        res.Message = cardTemplateRes.Message;
                        return res;
                    }

                    #region 转换小程序Path地址

                    var bonusJumpPath = string.Empty;
                    var bonusSupportPath = string.Empty;
                    var memberPricePath = string.Empty;

                    var dict = await GetWxMemberConfigLiteAppPath(item);
                    if (dict?.Count > 0)
                    {
                        if (dict.ContainsKey("bonusJumpPath"))
                        {
                            bonusJumpPath = string.Format("pages/index/index?scene={0}", System.Web.HttpUtility.UrlEncode(dict["bonusJumpPath"]));
                        }

                        if (dict.ContainsKey("bonusSupportPath"))
                        {
                            bonusSupportPath = string.Format("pages/index/index?scene={0}", System.Web.HttpUtility.UrlEncode(dict["bonusSupportPath"]));
                        }

                        if (dict.ContainsKey("memberPricePath"))
                        {
                            memberPricePath = string.Format("pages/index/index?scene={0}", System.Web.HttpUtility.UrlEncode(dict["memberPricePath"]));
                        }
                    }

                    #endregion

                    var rightsRequest = new OPService.WeixinCard.ContractModel.Requests.CardTemplateRightsUpdateRequest()
                    {
                        card_id = item.MemberCardTemplateID,
                        show_bonus = item.IsShowBonus,
                        show_favor = item.IsShowPromotion,
                    };

                    if (rightsRequest.show_bonus)
                    {
                        rightsRequest.bonus = new OPService.WeixinCard.ContractModel.Domain.CardTemplateRightsBonus()
                        {
                            init_bonus = 0,
                            bonus_value_word = item.BonusTitle,
                            bonus_jump_appid = item.BonusRedirectMiniAppID,
                            bonus_jump_word = item.BonusRedirectDesc,
                            bonus_jump_path = bonusJumpPath,
                            bonus_cost_word = item.BonusExchangeDesc,
                            bonus_support_appid = item.BonusExchangeMiniAppID,
                            bonus_support_path = bonusSupportPath
                        };
                    }

                    if (rightsRequest.show_favor)
                    {
                        rightsRequest.favor = new OPService.WeixinCard.ContractModel.Domain.CardTemplateRightsFavor()
                        {
                            //show_coupon = true,
                            member_price_word = item.PromotionDesc,
                            member_price_appid = item.PromotionMiniAppID,
                            member_price_path = memberPricePath,
                            member_price_title = item.PromotionTitle == 1 ? "MEMBER_ACTIVITY" : "MEMBER_PRICE",
                            favor_module_title = item.PromotionName == 1 ? "FAVOR" : "VIP"
                        };
                    }

                    //TODO 调用Ops权益设置接口
                    var rightsRes = await Mc.OPService.WeixinCard.Client.APIClient.Instance.CardTemplateRightsUpdateAsync(rightsRequest);
                }
            }

            return res;
        }

        /// <summary>
        /// 微信会员卡模板参数赋值
        /// </summary>
        /// <param name="item"></param>
        /// <param name="mainDto"></param>
        /// <returns></returns>
        private static async Task<ResponseModel> SetCardTemplateMainDto(Entity.WinXin.WxMemberCardConfig item, OPService.WeixinCard.ContractModel.Domain.CardTemplateMainDto mainDto)
        {
            var res = new ResponseModel();

            var backgroundImage = item.CardBackgroundConfigList.FirstOrDefault(t => t.Level == CardLevel.Level0)?.WxBackgroundImage;

            mainDto.appid = item.AppID;
            mainDto.title = item.CardName;
            mainDto.logo_url = item.WxCardLogo;
            mainDto.background_picture_url = backgroundImage;
            mainDto.total_quantity = 100000000;
            mainDto.service_phone = item.ServiceTelepPhone;
            mainDto.description = item.Instructions;
            mainDto.date_information = new OPService.WeixinCard.ContractModel.Domain.CardTemplateDateInformation() { type = "PERMANENT" };
            mainDto.code_mode = "SYSTEM_ALLOCATE";
            mainDto.need_display_level = true;
            mainDto.init_level = item.CardBackgroundConfigList.FirstOrDefault(t => t.IsDefault)?.Title;


            switch (item.MemberCodeShowWays)
            {
                case 0:
                    mainDto.code_type = "NONE_CODE";
                    break;
                case 1:
                    mainDto.code_type = "QRCODE";
                    break;
                case 2:
                    mainDto.code_type = "BAR_CODE";
                    break;
            }


            if (item.WxOpenCardFieldList?.Count > 0)
            {
                List<string> common_field_list = new List<string>();

                item.WxOpenCardFieldList.ForEach(t =>
                {
                    if (t.Field == WxOpenCardField.Mobile && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_MOBILE");
                    }
                    if (t.Field == WxOpenCardField.Gender && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_SEX");
                    }
                    if (t.Field == WxOpenCardField.UserName && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_NAME");
                    }
                    if (t.Field == WxOpenCardField.Birthday && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_BIRTHDAY");
                    }
                    if (t.Field == WxOpenCardField.Address && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_ADDRESS");
                    }
                    if (t.Field == WxOpenCardField.Email && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_EMAIL");
                    }
                    if (t.Field == WxOpenCardField.City && t.IsOpenCard)
                    {
                        common_field_list.Add("USER_FORM_FLAG_CITY");
                    }
                });
                mainDto.user_information_form = new OPService.WeixinCard.ContractModel.Domain.CardTemplateUserInformationForm() { common_field_list = common_field_list };
            }

            return res;
        }

        /// <summary>
        /// 微信会员变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> WxCardUpdate(WxCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();

            var response = await WxMemberCardBusiness.GetWxMemberCardConfig(request.MallID);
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
                if (userSNSInfo == null)
                {
                    return res;
                }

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

                    // 与 SNS UserID 绑定同一时机，回填入会有礼任务 UserID
                    await wxWhiteBoxJoinRewardPendingTaskRepo.BindUserIDAsync(wxConfig.GroupID, wxConfig.UserBusinessID, mallCard.Mobile, request.UserID);
                }
                else
                {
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

                //创建会员卡关系
                if (mallCardSns == null)
                {
                    mallCardSns = new MallCardSNS()
                    {
                        MallID = request.MallID,
                        SNSType = Mall.Enum.SNSType.WeiXin,
                        UserID = request.UserID,
                        RefID = wxMemberUserSNSInfo.WxCode,
                        OpenID = userSNSInfo.OauthID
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

        /// <summary>
        /// 获取小程序短码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="appID"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<string>> GetLiteAppShortCode(long mallID, string appID, string url)
        {
            var res = new ResponseModel<string>();
            var liteAppRes = await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GetShortCodeAsync(new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetWxaShortCodeRequest()
            {
                MallId = mallID,
                AppId = appID,
                OrignText = url
            });

            if (liteAppRes.Code != Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success)
            {
                res.Code = (int)liteAppRes.Code;
                res.Message = liteAppRes.Message;
                return res;
            }

            if (liteAppRes.Data == null)
            {
                return res;
            }

            res.Data = liteAppRes.Data.NewUrl;
            return res;
        }

        /// <summary>
        /// 获取微信会员卡配置小程序短码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="appID"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        private static async Task<ConcurrentDictionary<string, string>> GetWxMemberConfigLiteAppPath(Entity.WinXin.WxMemberCardConfig item)
        {
            ConcurrentDictionary<string, string> dict = new ConcurrentDictionary<string, string>();
            #region 转换小程序Path地址

            var mallID = item.MallID;

            //配置为集团时获取第一个商场ID
            if (item.Type == 2)
            {
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.ID == item.UserBusinessID && t.Status == Status.Normal);
                //业务池异常
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    return dict;
                }

                //获取业务池下第一个商场ID
                mallID = userBusinessPool.IDList[0];
            }

            var sysfunctionResIDList = new List<long>();
            if (item.BonusRedirectSysFunctionRes?.SysfunctionResID > 0)
            {
                sysfunctionResIDList.Add(item.BonusRedirectSysFunctionRes.SysfunctionResID);
            }
            if (item.BonusExchangeSysFunctionRes?.SysfunctionResID > 0)
            {
                sysfunctionResIDList.Add(item.BonusExchangeSysFunctionRes.SysfunctionResID);
            }
            if (item.PromotionSysFunctionRes?.SysfunctionResID > 0)
            {
                sysfunctionResIDList.Add(item.PromotionSysFunctionRes.SysfunctionResID);
            }

            var sysUrlRes = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Mall.Service.ContractModel.GetSysfunctionUrlListRequest() { SysfunctionResIDList = sysfunctionResIDList, MallID = mallID });

            if (sysUrlRes.Code == 1)
            {
                if (item.BonusRedirectSysFunctionRes?.SysfunctionResID > 0)
                {
                    var h5Url = sysUrlRes.Data.FirstOrDefault(t => t.SysfunctionResID == item.BonusRedirectSysFunctionRes.SysfunctionResID)?.Url;
                    var liteAppPathRes = await GetLiteAppShortCode(mallID, item.BonusRedirectMiniAppID, h5Url);
                    if (liteAppPathRes.Code == 1 && !string.IsNullOrEmpty(liteAppPathRes.Data))
                    {
                        dict.TryAdd("bonusJumpPath", liteAppPathRes.Data);
                    }
                }
                if (item.BonusExchangeSysFunctionRes?.SysfunctionResID > 0)
                {
                    var h5Url = sysUrlRes.Data.FirstOrDefault(t => t.SysfunctionResID == item.BonusExchangeSysFunctionRes.SysfunctionResID)?.Url;
                    var liteAppPathRes = await GetLiteAppShortCode(mallID, item.BonusExchangeMiniAppID, h5Url);
                    if (liteAppPathRes.Code == 1 && !string.IsNullOrEmpty(liteAppPathRes.Data))
                    {
                        dict.TryAdd("bonusSupportPath", liteAppPathRes.Data);
                    }
                }
                if (item.PromotionSysFunctionRes?.SysfunctionResID > 0)
                {
                    var h5Url = sysUrlRes.Data.FirstOrDefault(t => t.SysfunctionResID == item.PromotionSysFunctionRes.SysfunctionResID)?.Url;
                    var liteAppPathRes = await GetLiteAppShortCode(mallID, item.PromotionMiniAppID, h5Url);
                    if (liteAppPathRes.Code == 1 && !string.IsNullOrEmpty(liteAppPathRes.Data))
                    {
                        dict.TryAdd("memberPricePath", liteAppPathRes.Data);
                    }
                }
            }

            return dict;
            #endregion
        }

    }
}
