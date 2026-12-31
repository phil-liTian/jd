using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.User;
using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.User.Controllers.V1
{
    /// <summary>
    /// 基础用户信息接口
    /// </summary>
    [Route("Customization/User/pinganfu/v1")]
    public class PingAnFuController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        #endregion

        #region 通过用户ID获取用户信息

        /// <summary>
        /// 通过用户ID获取用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByOpenUserID/")]
        public async Task<APIResponse<GetUserByOpenUserIDModel>> GetUserByOpenUserID([FromBody]GetUserByOpenUserIDParam param)
        {
            var result = new APIResponse<GetUserByOpenUserIDModel>();
            if (string.IsNullOrWhiteSpace(param.OpenUserID))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUserByOpenUserID(param.OpenUserID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                return result;
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ou.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                var resUserConvert = UserTools.ResetMemberAPICode((int)resUser.Code, resUser.Message);
                result.Code = resUserConvert.Code;
                result.Message = resUserConvert.Message;
                return result;
            }

            //获取用户平安付长Token
            var userConnectRequest = new UserConnect.Protocol.Request.PafRefreshTokenRequest()
            {
                MallId = BasicInfo.MallID,
                Uid = ou.UserID
            };
            var userConnectResponse = await UserConnect.Client.UserConnectService.Instance.GetRefreshTokenAsync(userConnectRequest);
            result.Code = (int)userConnectResponse.Code;
            result.Message = userConnectResponse.Message;
            result.Data = new GetUserByOpenUserIDModel()
            {
                Token = userConnectResponse.Data.Token,
                Mid = userConnectResponse.Data.Mid
            };
            return result;
        }

        #endregion
    }
}
