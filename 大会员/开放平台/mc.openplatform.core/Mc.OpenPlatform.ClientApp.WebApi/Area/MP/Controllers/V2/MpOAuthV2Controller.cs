using Mc.MPUserIdentity.ContractModel;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.MP;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;



namespace Mc.OpenPlatform.ClientApp.WebApi.Area.MP.Controllers.V2
{
    [Route("MpUser/OAuth/v2")]
    public class MpOAuthV2Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static MpOAuthService mpoauthService = new MpOAuthService();

        /// <summary>
        /// 权限服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        /// <summary>
        /// 第三方开发者商户编号相关操作服务
        /// </summary>
        private static ThirdPartyShopCodeService tpscService = new ThirdPartyShopCodeService();

        #endregion
        /// <summary>
        /// 权限站点id
        /// </summary>
        private int SITEID = 47;

        /// <summary>
        /// 获取Token和用户信息接口（后端接口）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetToken/ByTicket/")]
        public async Task<APIResponse<GetMpUserTokenModel>> GetUserToken([FromBody]GetMpUserTokenParam param)
        {
            var result = new APIResponse<GetMpUserTokenModel>();
            result.Data = new GetMpUserTokenModel();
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
            var ticket = await mpoauthService.GetOAuthTempTicket(param.Ticket);
            if (ticket == null)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "未找到Ticket:" + param.Ticket;
                result.Data = null;
                return result;
            }

            if (ticket.ProjectID != BasicInfo.ProjectID || ticket.DeveloperInfoID != BasicInfo.DevID)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = "Ticket与开发者或商场不匹配";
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
            var ou = await mpoauthService.GetOpenUser(ticket.UserID, BasicInfo.ProjectID, BasicInfo.DevID);
            if (ou == null)
            {
                ou = new MpOpenUser();
                ou.CreateTime = DateTime.Now;
                ou.ProjectID = BasicInfo.ProjectID;
                ou.OpenUserID = Mc.Util.GUDIHelper.GetBy16();
                ou.Type = UserType.SP_MP;
                ou.UserID = ticket.UserID;
                ou.DeveloperInfoID = BasicInfo.DevID;
                //新增用户
                ou = await mpoauthService.AddOpenUser(ou);
            }

            //查询token信息
            var token = new MpOAuthToken();
            token.CreateTime = DateTime.Now;
            token.ProjectID = ticket.ProjectID;
            token.Status = Mc.Mall.Enum.Status.Normal;
            token.UserToken = Mc.Util.GUDIHelper.GetBy16();
            token.Type = UserType.SP_MP;
            token.EndTime = token.CreateTime.AddDays(WebConfig.TokenEndTime);
            token.UserID = ticket.UserID;
            token.DeveloperInfoID = BasicInfo.DevID;
            await mpoauthService.AddOAuthToken(token);

            //获取用户信息            
            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserDetailByID(token.UserID);
            if (cmsUser == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, cmsUser.Mobile);
            result.Data.Email = cmsUser.Email;
            result.Data.Name = cmsUser.Name;
            result.Data.RealName = cmsUser.RealName;
            result.Data.NickName = cmsUser.NickName;
            result.Data.Company = cmsUser.Company;
            result.Data.IdentityType = cmsUser.IdentityType;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.UserToken = token.UserToken;
            result.Data.MallID = cmsUser.MallIDList != null ? cmsUser.MallIDList.FirstOrDefault() : 0;
            result.Data.MallName = cmsUser.MallName;
            result.Data.ShopID = cmsUser.ShopIDList != null ? cmsUser.ShopIDList.FirstOrDefault() : 0;
            result.Data.ShopName = cmsUser.ShopName;
            result.Data.CmsUserID = cmsUser.ID;
            cmsUser.PermissionList.Where(x => x.SiteID == SITEID).ToList().ForEach(x =>
            {
                result.Data.PermissionList.Add(new Permission { Code = x.Name, Name = x.Desc });
            });
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            return result;
        }
    }
}
