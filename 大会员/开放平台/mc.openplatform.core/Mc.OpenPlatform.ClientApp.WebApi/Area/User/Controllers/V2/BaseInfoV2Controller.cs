using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Param;
using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V2
{
    /// <summary>
    /// 基础用户信息接口
    /// </summary>
    [Route("User/BaseInfo/v2")]
    public class BaseInfoV2Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        #region 通过token获取用户信息接口

        /// <summary>
        /// 获取用户信息接口[通过token]
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Get/ByToken")]
        public async Task<APIResponse<GetUserByTokenModel>> GetUserByToken([FromBody]GetUserByTokenParam param)
        {
            var result = new APIResponse<GetUserByTokenModel>();
            if (string.IsNullOrWhiteSpace(param.UserToken))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            //检查UserToken的正确性
            var checkResult = await authService.CheckToken(param.UserToken);
            if (checkResult.Code != (int)ClientCode.Success)
            {
                result.Code = (int)checkResult.Code;
                result.Message = checkResult.Message;
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(checkResult.Data.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = checkResult.Data.UserID });

            if (resUser.Code != 1 || resUser.Data == null)
            {
                switch (resUser.Code)
                {
                    case 311:
                        result.Code = (int)ClientCode.UserIsNull;
                        result.Message = ClientCode.UserIsNull.Description();
                        result.Data = null;
                        break;
                    default:
                        result.Code = (int)ClientCode.Fail;
                        result.Message = resUser.Message;
                        result.Data = null;
                        break;
                }
                return result;
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            result.Data = new GetUserByTokenModel();
            result.Data.OpenUserID = ou.OpenUserID;
            result.Data.NickName = resUser.Data.NickName;
            if (string.IsNullOrEmpty(resUser.Data.Avatar))
            {
                result.Data.Avatar = null;
            }
            else if (resUser.Data.Avatar.IndexOf("http://") > -1 || resUser.Data.Avatar.IndexOf("https://") > -1)
            {
                result.Data.Avatar = resUser.Data.Avatar;
            }
            else
            {
                result.Data.Avatar = Mc.Web.Util.ImageUtility.GetPhotoByUrl(resUser.Data.Avatar);
            }
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, resUser.Data.Mobile);
            result.Data.UserToken = param.UserToken;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.Expires = checkResult.Data.EndTime;

            return result;
        }

        #endregion

    }
}
