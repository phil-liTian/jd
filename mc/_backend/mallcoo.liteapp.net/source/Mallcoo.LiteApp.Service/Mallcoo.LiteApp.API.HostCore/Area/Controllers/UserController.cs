using Mallcoo.LiteApp.API.Service;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.ContractModel.DTO.User.Model;
using Mallcoo.LiteApp.Service.ContractModel.DTO.User.Params;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.API.HostCore.Area.Controllers
{
    [Route("User")]
    public class UserController : ApiControllerBase
    {
        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetWxMiniIdentity")]
        public async Task<APIResponse<WxMiniIdentityModel>> GetWxMiniIdentity(WxMiniIdentityRequest request)
        {
            try
            {
                UserService userService = new UserService();
                return await userService.GetWxMiniIdentity(request);
            }
            catch (Exception ex)
            {
                APIResponse<WxMiniIdentityModel> result = new APIResponse<WxMiniIdentityModel>()
                {
                    Code = Code.ApiReponseCode.Error,
                    Message = ex.Message,
                    Data = new WxMiniIdentityModel()
                };
                return result;
            }
        }

        /// <summary>
        /// 通过wx.login和getuserinfo的opentype获取用户的相关信息（包括unionid）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetWxMinUserInfo")]
        public async Task<APIResponse<WxMinUserInfoModel>> GetWxMinUserInfo(WxMinUserInfoRequest request)
        {
            try
            {
                UserService userService = new UserService();
                return await userService.GetWxMinUserInfo(request);
            }
            catch (Exception ex)
            {
                APIResponse<WxMinUserInfoModel> result = new APIResponse<WxMinUserInfoModel>()
                {
                    Code = Code.ApiReponseCode.Error,
                    Message = ex.Message,
                    Data = new WxMinUserInfoModel()
                };
                return result;
            }
        }

        #region 京东相关接口
        /// <summary>
        /// 获取小程序身份信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetJdMiniIdentity")]
        public async Task<APIResponse<JdMiniIdentityModel>> GetJdMiniIdentity(JdMiniIdentityRequest request)
        {
            try
            {
                UserService userService = new UserService();
                return await userService.GetJdMiniIdentity(request);
            }
            catch (Exception ex)
            {
                APIResponse<JdMiniIdentityModel> result = new APIResponse<JdMiniIdentityModel>()
                {
                    Code = Code.ApiReponseCode.Error,
                    Message = ex.Message,
                    Data = new JdMiniIdentityModel()
                };
                return result;
            }
        }
        /// <summary>
        /// 获取小程序手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetJdMiniMobile")]
        public async Task<APIResponse<JdMiniMobileModel>> GetJdMiniMobile(JdMiniIdentityRequest request)
        {
            try
            {
                UserService userService = new UserService();
                return await userService.GetJdMiniMobile(request);
            }
            catch (Exception ex)
            {
                APIResponse<JdMiniMobileModel> result = new APIResponse<JdMiniMobileModel>()
                {
                    Code = Code.ApiReponseCode.Error,
                    Message = ex.Message,
                    Data = new JdMiniMobileModel()
                };
                return result;
            }
        }
        #endregion
    }
}
