using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V1
{
    /// <summary>
    /// C端授权登录相关接口
    /// </summary>
    [Route("User/OAuth/v1")]
    public class OAuthController : BaseController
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

        #region 获取Token和用户信息接口（C端接口）

        /// <summary>
        /// 获取Token和用户信息接口（C端接口）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetToken/ByTicket/")]
        public async Task<APIResponse<GetUserTokenModel>> GetUserToken([FromBody]GetUserTokenParam param)
        {
            var result = new APIResponse<GetUserTokenModel>();
            if (string.IsNullOrWhiteSpace(param.Ticket))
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
                return result;
            }

            //查询Ticket
            var ticket = await oauthService.GetOAuthTempTicket(param.Ticket);
            if (ticket == null)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "未找到Ticket:"+param.Ticket;//ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            if (ticket.ProjectID != BasicInfo.ProjectID || ticket.DeveloperInfoID != BasicInfo.DevID)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "Ticket与开发者或商场不匹配";//ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            //判断Ticket是否已经失效
            if ((DateTime.Now - ticket.UpdateTime).Minutes > WebConfig.TicketEndTime)
            {
                result.Code = (int)ClientCode.TicketExpired;
                result.Message = ClientCode.TicketExpired.Description();
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(ticket.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                ou = new OpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = BasicInfo.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_Lapp;
                ou.UserID = ticket.UserID;
                ou.DeveloperInfoID = BasicInfo.DevID;
                //新增用户
                ou = await oauthService.AddOpenUser(ou);
            }

            //查询token信息
            var token = new OAuthToken();
            token.CreateTime = DateTime.Now;
            token.ProjectID = ticket.ProjectID;
            token.Status = Mc.Mall.Enum.Status.Normal;
            token.UserToken = Mc.Util.GUDIHelper.GetBy16();
            token.Type = UserType.SP_Lapp;
            token.EndTime = token.CreateTime.AddDays(WebConfig.TokenEndTime);
            token.UserID = ticket.UserID;
            token.DeveloperInfoID = BasicInfo.DevID;
            await oauthService.AddOAuthToken(token);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ticket.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                result.Code = (int)ClientCode.DataEroor;
                result.Message = ClientCode.DataEroor.Description();
                result.Data = null;
                return result;
            }

            result.Data = new GetUserTokenModel();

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
            result.Data.NickName = resUser.Data.NickName;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Data.UserToken = token.UserToken;
            var expires = token.EndTime - DateTime.Now;
            result.Data.Expires = Convert.ToInt64(Math.Round(expires.TotalMinutes));
            result.Data.UserName = resUser.Data.UserName;
            result.Data.Gender = resUser.Data.Gender.HasValue ? (int)resUser.Data.Gender.Value : 0;
            result.Data.Age = resUser.Data.Age;
            result.Data.Birthday = resUser.Data.Birthday.HasValue ? resUser.Data.Birthday.Value.ToString("yyyy-MM-dd") : "";
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            return result;
        }

        #endregion

        #region 通过Ticket获取OpenUserID和用户信息接口

        /// <summary>
        /// 通过Ticket获取OpenUserID和用户信息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOpenUserID/ByTicket/")]
        public async Task<APIResponse<GetOpenUserIDModel>> GetOpenUserID([FromBody]GetOpenUserIDParam param)
        {
            var result = new APIResponse<GetOpenUserIDModel>();
            if (string.IsNullOrWhiteSpace(param.Ticket))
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
                return result;
            }

            //查询Ticket
            var ticket = await oauthService.GetOAuthTempTicket(param.Ticket);
            if (ticket == null)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            if (ticket.ProjectID != BasicInfo.ProjectID || ticket.DeveloperInfoID != BasicInfo.DevID)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                result.Data = null;
                return result;
            }

            //判断Ticket是否已经失效
            if ((DateTime.Now - ticket.UpdateTime).Minutes > WebConfig.TicketEndTime)
            {
                result.Code = (int)ClientCode.TicketExpired;
                result.Message = ClientCode.TicketExpired.Description();
                result.Data = null;
                return result;
            }

            //查询用户是否存在
            var ou = await oauthService.GetOpenUser(ticket.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                ou = new OpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = BasicInfo.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_Lapp;
                ou.UserID = ticket.UserID;
                ou.DeveloperInfoID = BasicInfo.DevID;
                //新增用户
                ou = await oauthService.AddOpenUser(ou);
            }

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest() { MallID = BasicInfo.MallID, UID = ticket.UserID });
            if (resUser.Code != 1 || resUser.Data == null)
            {
                result.Code = (int)ClientCode.DataEroor;
                result.Message = ClientCode.DataEroor.Description();
                result.Data = null;
                return result;
            }

            result.Data = new GetOpenUserIDModel();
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
            result.Data.NickName = resUser.Data.NickName;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.WXOpenID = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputWXID, resUser.Data.WXOPenID);
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            return result;
        }

        #endregion

        #region 更新Token过期时间（C端接口）

        /// <summary>
        /// 更新Token过期时间（C端接口）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RefreshToken/")]
        public async Task<APIResponse<long>> RefreshToken([FromBody]RefreshTokenParam param)
        {
            var result = new APIResponse<long>();
            if (string.IsNullOrWhiteSpace(param.UserToken))
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //检查UserToken的正确性
            var checkResult = await authService.CheckToken(param.UserToken.Trim());
            if (checkResult.Code != (int)ClientCode.Success)
            {
                result.Code = (int)checkResult.Code;
                result.Message = checkResult.Message;
                return result;
            }

            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            var oat = await oauthService.RefreshToken(param.UserToken.Trim(), WebConfig.TokenEndTime);
            var expiredTime = oat.EndTime - DateTime.Now;
            result.Data = Convert.ToInt64(Math.Round(expiredTime.TotalMinutes));
            return result;
        }

        #endregion
    }
}
