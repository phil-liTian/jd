using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Param;
using Mc.OpenPlatform.Service.WebApi.Controllers;
using Mc.OpenPlatform.Service.OAuth;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.Service.WebApi.Area.User.Controllers.V1
{
    /// <summary>
    /// 授权登录、开发者及应用相关接口
    /// </summary>
    [Route("User/OAuth/v1")]
    public class OAuthController : BaseController
    {
        /// <summary>
        /// 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser
        /// 如果没有，则新增一条，并将新赠的返回
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOpenUser/ByTPSTID/")]
        public async Task<GetOpenUserByCreateResponse> GetOpenUserByCreate(GetOpenUserByCreateParam request)
        {
            GetOpenUserByCreateResponse response = null;
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || string.IsNullOrWhiteSpace(request.TPSTID))
            {
                response = new GetOpenUserByCreateResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            response = await OAuthService.GetInstance.GetOpenUserByCreate(request);
            return response;
        }

        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的OpenUser
        /// 如果没有，则新增一条，并将新增的OpenUser返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOpenUser/ByDevID")]
        public async Task<GetOpenUserByDevIDResponse> GetOpenUserByDevID(GetOpenUserByDevIDParam request)
        {
            GetOpenUserByDevIDResponse response = null;
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.DevID <= 0)
            {
                response = new GetOpenUserByDevIDResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            response = await OAuthService.GetInstance.GetOpenUserByDevID(request);
            return response;
        }

        /// <summary>
        /// 根据PublicKey来获取对应的应用信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetApp/ByPubKey")]
        public async Task<GetAppByPubKeyResponse> GetAppByPubKey(GetAppByPubKeyParam request)
        {
            GetAppByPubKeyResponse response = null;
            if (request == null || string.IsNullOrWhiteSpace(request.PublicKey)
                || string.IsNullOrWhiteSpace(request.ApiName))
            {
                response = new GetAppByPubKeyResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            response = await OAuthService.GetInstance.GetAppByPubKey(request);
            return response;
        }


        /// <summary>
        /// 根据OpenUserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的User
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetUser/ByOpenUID")]
        public async Task<GetUserByOpenUIDResponse> GetUserByOpenUID(GetUserByOpenUIDParam request)
        {
            GetUserByOpenUIDResponse response = null;
            if (request == null || request.MallID <= 0 || request.DevID <= 0 || string.IsNullOrWhiteSpace(request.OpenUID))
            {
                response = new GetUserByOpenUIDResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();

                return response;
            }
            response = await OAuthService.GetInstance.GetUserByOpenUID(request);

            return response;
        }


        #region 授权登录接口 包含接口权限验证  用户Ticket生成
        /// <summary>
        /// 检查接口权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Check/Authority")]
        public async Task<CheckAPIAuthorityResponse> CheckAPIAuthority(CheckAPIAuthorityParam request)
        {
            CheckAPIAuthorityResponse response = null;
            if (request == null || string.IsNullOrWhiteSpace(request.PublicKey) || string.IsNullOrWhiteSpace(request.AppID))
            {
                response = new CheckAPIAuthorityResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            if (string.IsNullOrWhiteSpace(request.APIName))
            {
                request.APIName = "/User/OAuth/BaseInfo/";
            }
            response = await OAuthService.GetInstance.CheckAPIAuthority(request);
            return response;
        }

        /// <summary>
        /// 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
        /// 如果用户不存在，则新增一条，同时新增Ticket返回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetTicket/ByDevID")]
        public async Task<GetAuthTempTicketResponse> GetTicketByDevID(GetTicketByDevIDParam request)
        {
            GetAuthTempTicketResponse response = null;
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.DevID <= 0)
            {
                response = new GetAuthTempTicketResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            response = await OAuthService.GetInstance.GetTicketByDevID(request);
            return response;
        }

        /// <summary>
        /// 根据UserID + DevID + MallID检查对应的用户是否已做过授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Check/IsUserAuthored")]
        public async Task<CheckUserAuthorityResponse> CheckIsUserAuthored(GetTicketByDevIDParam request)
        {
            CheckUserAuthorityResponse response = null;
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.DevID <= 0)
            {
                response = new CheckUserAuthorityResponse();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            return await OAuthService.GetInstance.CheckIsUserAuthored(request);
        }
        #endregion

    }
}
