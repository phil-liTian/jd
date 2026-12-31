using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using OpenServiceModel = Mc.OPService.ContractModel;
using OpenServiceCore = Mc.OPService.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.ClientApp.API.HostCore.Util;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 微信分享
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MPController : BaseApiController
    {
        #region 根据code获取网页授权access_token
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.UserTokenModel> GetUserToken(long MallID = 0, string code = null)
        {
            OpenServiceModel.ResponseModel<OpenServiceModel.UserTokenModel> result = new OpenServiceModel.ResponseModel<OpenServiceModel.UserTokenModel>();
            if (string.IsNullOrWhiteSpace(code))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "code不正确";
                return result;
            }
            if (!(MallID > 0))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入MallID";
                return result;
            }

            OpenServiceModel.UserTokenPostRequest request = new OpenServiceModel.UserTokenPostRequest()
            {
                MallID = MallID,
                code = code
            };
            result = Mc.OPService.Client.APIClient.GetInstance.GetUserToken(request);
            return result;
        }

        #endregion

        #region 获取用户信息
        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.UserInfoModel> GetUserInfo(long MallID = 0, string access_token = null)
        {
            OpenServiceModel.ResponseModel<OpenServiceModel.UserInfoModel> result = new OPService.ContractModel.ResponseModel<OPService.ContractModel.UserInfoModel>();
            if (string.IsNullOrWhiteSpace(access_token))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "code不正确";
                return result;
            }
            if (!(MallID > 0))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入MallID";
                return result;
            }
            OpenServiceModel.UserInfoRequest request = new OpenServiceModel.UserInfoRequest()
            {
                MallID = MallID,
                access_token = access_token,
            };
            result = OPService.Client.APIClient.GetInstance.GetUserInfo(request);
            return result;
        }
        #endregion

        #region 根据mallID获取MPAppID
        /// <summary>
        /// 根据mallID获取MPAppID
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<string> GetMPAppID(long MallID)
        {
            OpenServiceModel.ResponseModel<string> result = new OpenServiceModel.ResponseModel<string>();
            if (!(MallID > 0))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入MallID";
                return result;
            }
            OpenServiceModel.MPConfigRequest request = new OpenServiceModel.MPConfigRequest()
            {
                MallID = MallID,
            };
            result = Mc.OPService.Client.APIClient.GetInstance.GetMPAppID(request);
            return result;
        }
        #endregion

        #region 是否授权给艾逛第三方平台
        /// <summary>
        /// 是否授权给艾逛第三方平台
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="appID"></param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<bool> IsAuthorized(long MallID, string appID)
        {
            OpenServiceModel.ResponseModel<bool> result = new OpenServiceModel.ResponseModel<bool>();
            if (!(MallID > 0))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入MallID";
                return result;
            }
            OpenServiceModel.IsAuthorizedRequest request = new OpenServiceModel.IsAuthorizedRequest()
            {
                MallID = MallID,
                appID = appID
            };
            result = Mc.OPService.Client.APIClient.GetInstance.IsAuthorized(request);
            return result;
        }
        #endregion

        #region 生成微信JS-SDK权限配置
        /// <summary>
        /// 生成微信JS-SDK权限配置
        /// </summary>
        /// <param name="url">请求页面url</param>
        /// <returns></returns>[FromBody]WxConfigRequest request[FromBody]MallGetRequest request
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel> GetWxConfig(OpenServiceModel.SigParamsPostRequest request)
        {
            OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel> result = new OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel>();

            if (request==null || string.IsNullOrWhiteSpace(request.SigUrl))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入正确的url";
                return result;
            }

            //生成签名
            return Mc.OPService.Client.APIClient.GetInstance.GetSigParams(request);
        }

        #region 生成微信JS-SDK权限配置 猫管家
        /// <summary>
        /// 生成微信JS-SDK权限配置
        /// </summary>
        /// <param name="url">请求页面url</param>
        /// <returns></returns>[FromBody]WxConfigRequest request[FromBody]MallGetRequest request
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel> GetWxConfigForMGJ(OpenServiceModel.SigParamsPostRequest request)
        {
            OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel> result = new OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel>();

            if (request!=null && string.IsNullOrWhiteSpace(request.SigUrl))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入正确的url";
                return result;
            }

            request.MallID = WebConfig.MGJDefault_MallID;

            //生成签名
            return Mc.OPService.Client.APIClient.GetInstance.GetSigParams(request);
        }
        #endregion

        /// <summary>
        /// 生成微信JS-SDK权限配置--卡券签名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.CardSignModel> GetWxConfig_WxCard(OpenServiceModel.CardSignPostRequest request)
        {
            //生成签名
            return Mc.OPService.Client.APIClient.GetInstance.GetCardSign(request);
        }
        #endregion

        #region 获取摇周边的设备及用户信息
        [HttpPost]
        public string GetShakeInfo()
        {
            return null;
        }
        #endregion
    }
}