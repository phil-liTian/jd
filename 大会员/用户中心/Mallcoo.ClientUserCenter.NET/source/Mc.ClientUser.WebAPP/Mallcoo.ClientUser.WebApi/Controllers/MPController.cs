using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;
using OpenServiceCore = Mc.OPService.Code;
using OpenServiceModel = Mc.OPService.ContractModel;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 微信分享
    /// </summary>
    public class MPController : BaseApiController
    {
        #region 根据code获取网页授权access_token
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.UserTokenModel> GetUserToken(long MallID = 0, string code = null, OPService.Enum.PlatForm platForm = OPService.Enum.PlatForm.WeiXin)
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
                code = code,
                PlatForm = platForm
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
        /// <param name="platForm">默认微信</param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.UserInfoModel> GetUserInfo(long MallID = 0, string openid = null, string access_token = null, OPService.Enum.PlatForm platForm = OPService.Enum.PlatForm.WeiXin)
        {
            OpenServiceModel.ResponseModel<OpenServiceModel.UserInfoModel> result = new OPService.ContractModel.ResponseModel<OPService.ContractModel.UserInfoModel>();
            if (!(MallID > 0))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入MallID";
                return result;
            }
            OpenServiceModel.UserInfoRequest request = new OpenServiceModel.UserInfoRequest()
            {
                MallID = MallID,
                PlatForm = platForm,
                openid = openid,
                access_token = access_token
            };
            result = OPService.Client.APIClient.GetInstance.GetUserInfo(request);
            return result;
        }
        #endregion
 
        #region 根据code 获取网页授权 access_token 再 根据access_token 获取用户信息
        /// <summary>
        /// 根据code 获取网页授权 access_token 再 根据access_token 获取用户信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="code"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceUserTokenAndInfoCModelResponse GetUserTokenAndInfo(long MallID = 0, string code = null, OPService.Enum.PlatForm platForm = OPService.Enum.PlatForm.WeiXin)
        {
            OpenServiceUserTokenAndInfoCModelResponse result = new OpenServiceUserTokenAndInfoCModelResponse();
            result.Data = new OpenServiceUserTokenAndInfoCModel();

            //根据code 获取网页授权 access_token
            OpenServiceModel.UserTokenPostRequest reqToken = new OpenServiceModel.UserTokenPostRequest()
            {
                MallID = MallID,
                PlatForm = platForm,
                code = code,
            };
            var resToken = Mc.OPService.Client.APIClient.GetInstance.GetUserToken(reqToken);

            //根据access_token 获取用户信息
            if (resToken.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                result.Code = resToken.Code.GetValue();
                result.Message = resToken.Message;
                return result;
            }
                result.Data.Access_Token = resToken.Data.access_token;
                result.Data.Expires_In = resToken.Data.expires_in;
                result.Data.OpenID = resToken.Data.openid;
                OpenServiceModel.UserInfoRequest request = new OpenServiceModel.UserInfoRequest()
                {
                    MallID = MallID,
                    PlatForm = platForm,
                    openid = resToken.Data.openid,
                access_token = resToken.Data.access_token
            };
            var resInfo = OPService.Client.APIClient.GetInstance.GetUserInfo(request);
            if (resInfo.Code == Mc.OPService.Code.CodeEnum.Success)
                {
                    result.Data.Mobile = resInfo.Data.Mobile;
                }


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
        public OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel> GetWxConfig([FromBody]OpenServiceModel.SigParamsPostRequest request)
        {
            OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel> result = new OpenServiceModel.ResponseModel<OpenServiceModel.SigParamsModel>();

            if (request == null)
            {
                result.Code = OpenServiceCore.CodeEnum.PARAM_ERROR;
                result.Message = "参数有误";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.SigUrl))
            {
                result.Code = OpenServiceCore.CodeEnum.Fail;
                result.Message = "请输入正确的url";
                return result;
            }

            //生成签名
            return Mc.OPService.Client.APIClient.GetInstance.GetSigParams(request);
        }

        /// <summary>
        /// 生成微信JS-SDK权限配置--卡券签名
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public OpenServiceModel.ResponseModel<OpenServiceModel.CardSignModel> GetWxConfig_WxCard([FromBody]OpenServiceModel.CardSignPostRequest request)
        {
            //生成签名
            return Mc.OPService.Client.APIClient.GetInstance.GetCardSign(request);
        }
        #endregion

        #region 获取微信分享内容
        /// <summary>
        /// 获取微信分享内容
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPShareGetResponse> GetMPShare([FromBody]MallGetRequest request)
        {
            MPShareGetResponse result = new MPShareGetResponse();
            Service.ContractModel.MallGetResponse mallRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallAsync(request);

            if (mallRes.Code != CodeEnum.Success.GetValue())
            {
                result.Code = mallRes.Code;
                result.Message = mallRes.Message;
                return result;
            }

            if (mallRes.Data != null)
            {
                result.Data.MallID = mallRes.Data.ID;
                result.Data.Title = "【" + mallRes.Data.Name + "】微官网，等你来体验";
                result.Data.Content = "商户指南、优惠、地图、娱乐......指尖上的【" + mallRes.Data.Name + "】，全在这里。";
                result.Data.Image = mallRes.Data.Photo;
            }
            return result;
        }
        #endregion

    }
}