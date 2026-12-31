using Mc.ClientUser.Service.ContractModel;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.ClientWrap
{

    /// <summary>
    /// 封装用户中心相关客户端方法
    /// </summary>
    [DependencyIoc(typeof(IUserCenterClientWrap))]
    public class UserCenterClientWrap : IUserCenterClientWrap
    {
        /// <summary>
        /// 获取微信小程序openId
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<string> GetWxMiniOpenId(long mallID, long userId)
        {
            var userReq = new ClientUser.Service.ContractModel.GetUserSNSInfoRequest
            {
                MallID = mallID,
                UserID = userId,
                SNSType = Mall.Enum.SNSType.WeiXin
            };
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(userReq);
            if (userInfo.Code != 1 || userInfo.Data == null || string.IsNullOrEmpty(userInfo.Data.WxMiniOpenID))
            {
                return "";
            }
            return userInfo.Data.WxMiniOpenID;
        }


        /// <summary>
        /// 获取微信openId
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<string> GetWxOpenId(long mallID, long userId)
        {
            var userReq = new ClientUser.Service.ContractModel.GetUserSNSInfoRequest
            {
                MallID = mallID,
                UserID = userId,
                SNSType = Mall.Enum.SNSType.WeiXin
            };
            var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(userReq);
            if (userInfo.Code != 1 || userInfo.Data == null || string.IsNullOrEmpty(userInfo.Data.OpenID))
            {
                return "";
            }
            return userInfo.Data.OpenID;
        }


        /// <summary>
        /// 获取品牌方信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<string> GetBrandId(long mallID)
        {
            //return new Tuple<string, string>("4983", "wx8b43d1581662df71");
            var wxCardConfigReq = new ClientUser.Service.ContractModel.GetWxMemberCardConfigRequest
            {
                MallID = mallID
            };
            GetWxMemberCardConfigResponse wxCardConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxMemberCardConfigAsync(wxCardConfigReq);
            if (wxCardConfig.Code != 1 || wxCardConfig.Data == null || !wxCardConfig.Data.IsOpen)
            {
                return null;
            }

            //如果是商场配置，取外层的品牌Id
            if (wxCardConfig.Data.Type == 1)
            {
                return wxCardConfig.Data.BrandID;
            }

            if (wxCardConfig.Data.BusPoolBrandConfigList == null || wxCardConfig.Data.BusPoolBrandConfigList.Count <= 0)
            {
                return null;
            }
            var brandConfig = wxCardConfig.Data.BusPoolBrandConfigList.Find(p => p.MallID == mallID);
            if (brandConfig == null)
            {
                return null;
            }
            return brandConfig.BrandID;
        }


        /// <summary>
        /// 用户开卡通知
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="openId"></param>
        /// <param name="eventTIme"></param>
        /// <param name="activityId">入会有礼活动ID（小白盒拉新场景，用于幂等）</param>
        /// <param name="rewardPoints">入会有礼奖励积分数（小白盒拉新场景）</param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UserOpenCardNotify(long mallID, string code, string openId, DateTime eventTIme, string activityId, int rewardPoints)
        {
            var userReq = new ClientUser.Service.ContractModel.WxUserCardOpenCardNotifyRequest
            {
                MallID = mallID,
                Code = code,
                OpenID = openId,
                EventTime = eventTIme,
                ActivityId = activityId,
                RewardPoints = rewardPoints
            };
            var notifyResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UserOpenCardNotifyAsync(userReq);
            if (notifyResult.Code != 1)
            {
                return new Tuple<bool, string>(false, notifyResult.Message);
            }
            return new Tuple<bool, string>(true, "成功");
        }


        /// <summary>
        /// 会员卡激活通知
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <param name="openId"></param>
        /// <param name="appId"></param>
        /// <param name="eventTIme"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> MemberCardActivateNotify(long mallID, string code, string openId, string appId, DateTime eventTIme)
        {
            var userReq = new ClientUser.Service.ContractModel.WxUserCardOpenCardNotifyRequest
            {
                MallID = mallID,
                Code = code,
                OpenID = openId,
                AppID = appId,
                EventTime = eventTIme
            };
            var notifyResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.MemberCardActivateNotifyAsync(userReq);
            if (notifyResult.Code != 1)
            {
                return new Tuple<bool, string>(false, notifyResult.Message);
            }
            return new Tuple<bool, string>(true, "成功");
        }

        /// <summary>
        /// 获取微信会员卡业务配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ClientWrapResponse<WxMemberBusConfigResponse>> GetWxMemberBusConfigAsync(long mallID)
        {
            ClientWrapResponse<WxMemberBusConfigResponse> result = new ClientWrapResponse<WxMemberBusConfigResponse>()
            {
                Data = new WxMemberBusConfigResponse()
            };

            var userReq = new GetWxMemberBusConfigRequest
            {
                MallID = mallID
            };
            GetWxMemberBusConfigResponse preResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetWxMemberBusConfigAsync(userReq);
            result.Code = preResponse.Code;
            result.Message = preResponse.Message;

            if (preResponse.Code == 1)
            {
                result.Data = new WxMemberBusConfigResponse()
                {
                    IsAdmission = preResponse.Data.IsAdmission,
                    IsWaitRecordBonusRemind = preResponse.Data.IsWaitRecordBonusRemind,
                    BonusRemindPopupPhoto = preResponse.Data.BonusRemindPopupPhoto,
                    BonusRemindPageList = preResponse.Data.BonusRemindPageList
                };
            }
            return result;
        }
    }
}
