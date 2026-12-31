using Mc.ClientUser.Business;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.WinXin;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MVip.Contract.Model;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        /// 微信会员卡开卡回调通知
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

            //清除旧关联关系
            await wxMemberUserSNSInfoRepo.UpdateManyAsync(t => t.MallID == request.MallID
            && t.MiniOpenID == request.OpenID
            && t.WxCode == request.Code
            && t.MemberCardTemplateID == wxConfig.MemberCardTemplateID
            && t.Status == Status.Normal,
            WxMemberUserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.W1);

            var wxMemberUserSNSInfo = new Entity.WinXin.WxMemberUserSNSInfo()
            {
                MallID = request.MallID,
                GroupID = wxConfig.GroupID,
                UserBusinessID = wxConfig.UserBusinessID,
                MiniOpenID = request.OpenID,
                WxCode = request.Code,
                MemberCardTemplateID = wxConfig.MemberCardTemplateID,
                WxUserCardStatus = opData.user_card_status,
                NickName = opData.nickname,
                Avatar = opData.head_image_url
            };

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
                            wxMemberUserSNSInfo.Mobile = MobileUtility.FormatInternationalPhoneNumber(item.value);
                        }
                        else
                        {
                            var user = await userRepo.GetAsync(t => t.Mobile == item.value && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted);
                            if (user != null)
                            {
                                //如果根据手机号能找到用户，表示是历史用户，我们不作国际手机号的特殊处理
                                wxMemberUserSNSInfo.Mobile = item.value;
                            }
                            else
                            {
                                //如果没有找到用户，则表示是新用户，我们可以做国际手机号的特殊处理
                                wxMemberUserSNSInfo.Mobile = MobileUtility.FormatInternationalPhoneNumber(item.value);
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

            wxMemberUserSNSInfo.OpenCardFieldList = wxOpenCardFieldList;

            //绑定微信会员卡与商场会员卡关系
            //await BindWxMemberSNSInfo(request.MallID, request.OpenID, wxMemberUserSNSInfo);
            await wxMemberUserSNSInfoRepo.InsertAsync(wxMemberUserSNSInfo, WriteConcern.Acknowledged);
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
            await wxMemberUserSNSInfoRepo.FindOneAndUpdateAsync(t=>t.ID== wxMemberUserSNSInfo.ID,
                WxMemberUserSNSInfoRepo.Update.Set(t=>t.UserID,userSnsInfo.UserID)
                .Set(t=>t.UpdateTime,DateTime.Now));

            //同步第三方应用
            await mallCardSNSTaskRepo.InsertAsync(new Entity.Task.MallCardSNSTask() { UserID = userSnsInfo.UserID, Act = 1, MallID = request.MallID, OpenID = request.OpenID });

            return res;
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
            if (request == null || request.IDList == null || request.IDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            return await WxMemberCardBusiness.WxMemberConfigNotify(request);
        }

        /// <summary>
        /// 绑定微信会员卡与用户关系
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="miniOpenID"></param>
        /// <param name="wxMemberUserSNSInfo"></param>
        /// <returns></returns>
        private static async Task BindWxMemberSNSInfo(long mallID, string miniOpenID, WxMemberUserSNSInfo wxMemberUserSNSInfo)
        {
            var openID = string.Empty;
            var wxOpenidAndMimi = await wxOpenidAndMimiRepo.GetAsync(t => t.MallID == mallID && t.MiniOpenID == miniOpenID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (wxOpenidAndMimi == null)
            {
                return;
            }

            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == wxOpenidAndMimi.OpenID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == SNSType.WeiXin, readPreference: ReadPreference.PrimaryPreferred);
            if (userSnsInfo == null)
            {
                return;
            }

            var userContext = await ThirdPartContext.GetUserHelper(mallID);
            var mallCard = await userContext.GetMallCard(mallID, userSnsInfo.UserID);
            if (mallCard == null)
            {
                return;
            }

            wxMemberUserSNSInfo.UserID = mallCard.UID;
            var mallCardSns = await mallCardSNSRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.UserID == mallCard.UID && t.SNSType == Mall.Enum.SNSType.WeiXin, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCardSns != null)
            {
                return;
            }

            mallCardSns = new MallCardSNS()
            {
                MallID = mallID,
                SNSType = Mall.Enum.SNSType.WeiXin,
                UserID = mallCard.UID,
                RefID = wxMemberUserSNSInfo.WxCode,
                OpenID = userSnsInfo.OauthID
            };

            await mallCardSNSRepo.DeleteManyAsync(t => t.MallID == mallID && t.Status != Mall.Enum.Status.Normal && t.UserID == mallCard.UID && t.SNSType == Mall.Enum.SNSType.WeiXin);
            await mallCardSNSRepo.InsertAsync(mallCardSns);
        }

        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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

            //为空设置默认图片
            if (string.IsNullOrEmpty(wxMemberBusConfig.BonusRemindPopupPhoto))
            {
                wxMemberBusConfig.BonusRemindPopupPhoto = "sp_mall/75/a6/d0/4c-2a15-4b77-9f65-89f7f4eb8118.png";
            }
            res.Data = ModelConverter.ConvertObject<Entity.WinXin.WxMemberBusConfig, WxMemberBusConfigModel>(wxMemberBusConfig);

            return res;
        }
    }
}
