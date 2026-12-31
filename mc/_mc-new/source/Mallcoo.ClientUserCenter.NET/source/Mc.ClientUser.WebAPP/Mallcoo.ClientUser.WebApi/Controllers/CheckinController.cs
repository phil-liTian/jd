using Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;
using Mc.ClientUser.API.HostCore.Proxy;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class CheckinController : BaseApiController
    {
        /// <summary>
        /// 签到规则基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCheckinRuleBasicInfoResponse> GetCheckinRuleBasicInfo([FromBody] GetCheckinRuleBasicInfoRequest request)
        {
            var result = await Service.Client.APIClient.GetInstance.GetCheckinRuleBasicInfoAsync(request);
            if (result?.Data != null && result.Data.IsOpenCheckinForWecom && result.Data.WecomConfigInfo != null)
            {
                if (result.Data.WecomConfigInfo.Title.IsFalsy())
                {
                    result.Data.WecomConfigInfo.Title = "关注企微签到领取好礼";
                }

                if (result.Data.WecomConfigInfo.SubTitle.IsFalsy())
                {
                    result.Data.WecomConfigInfo.SubTitle = "长按识别下方二维码，关注企微后即可签到";
                }
            }

            return result;
        }

        /// <summary>
        /// 用户关注企微状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<EnterpriseWxCheckResponse> FollowStatusForWecom([FromBody] EnterpriseWxCheckRequest request)
        {
            var result = new EnterpriseWxCheckResponse
            {
                Data = new EnterpriseWxCheckData()
            };

            // var response = await Service.Client.APIClient.GetInstance.CheckInBeforeAsync(request);
            var requestForBasicInfo = new GetCheckinRuleBasicInfoRequest();
            requestForBasicInfo.MallID = request.MallID;
            var response = await Service.Client.APIClient.GetInstance.GetCheckinRuleBasicInfoAsync(requestForBasicInfo);
            if (response == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (response.IsNotSuccess() || response.Data == null)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            try
            {
                if (response.Data.WecomConfigInfo.SupportMulti)
                {
                    return await CheckFollowedByConfigIdAsync(response.Data.WecomConfigInfo?.ConfigID);
                }

                return await CheckFollowedByMallIdAsync(request.MallID);
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
        }

        /// <summary>
        /// 检测是否关注过企微
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task<EnterpriseWxCheckResponse> CheckFollowedByMallIdAsync(long mallId)
        {
            var request = new EnterpriseWxCheckByMcUserIsFollowerRequest
            {
                UserId = UID,
                MallId = mallId
            };

            var response = await EnterpriseWxApiClient.GetInstance.CheckFollowedAsync(request);
            return BuildResultWithEnterpriseWxCheckResponse(response);
        }

        /// <summary>
        /// 检测是否关注企微（最新的企微配置）
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        private async Task<EnterpriseWxCheckResponse> CheckFollowedByConfigIdAsync(string configId)
        {
            var request = new EnterpriseWxCheckMcUserIsFollowerRequest
            {
                UserId = UID,
                BusinessConfigId = long.TryParse(configId ?? "0", out var businessConfigId) ? businessConfigId : 0L
            };

            var response = await EnterpriseWxApiClient.GetInstance.CheckFollowedAsync(request);
            return BuildResultWithEnterpriseWxCheckResponse(response);
        }

        /// <summary>
        /// 根据企微关注返回信息构建返回结果
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static EnterpriseWxCheckResponse BuildResultWithEnterpriseWxCheckResponse(EnterpriseWxCheckMcUserIsFollowerResponse response)
        {
            var result = new EnterpriseWxCheckResponse
            {
                Data = new EnterpriseWxCheckData()
            };

            if (response == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (response.IsNotSuccess())
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            result.Data.IsFollowedUserForWecom = response.IsFollowed();
            return result;
        }

    }
}