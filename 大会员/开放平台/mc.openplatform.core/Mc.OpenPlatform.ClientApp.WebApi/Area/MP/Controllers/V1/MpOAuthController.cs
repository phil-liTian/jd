using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.MP;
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



namespace Mc.OpenPlatform.ClientApp.WebApi.Area.MP.Controllers.V1
{
    [Route("MpUser/OAuth/v1")]
    public class MpOAuthController : BaseController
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
        /// 获取Token和用户信息接口（后端接口） 没有访问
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
            var cmsUser = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(token.UserID);
            if (cmsUser == null)
            {
                result.Code = (int)ClientCode.UserIsNull;
                result.Message = ClientCode.UserIsNull.Description();
                result.Data = null;
                return result;
            }
            //获取商家id和第三方商户代码
            if (cmsUser.IdentityType == MPUserIdentity.Enum.CMSUserType.ShopUser && cmsUser.ShopIDList != null && cmsUser.ShopIDList.Count > 0)
            {
                var third = await tpscService.Get(BasicInfo.MallID, BasicInfo.DevID, cmsUser.ShopIDList.First());
                if (third != null)
                {
                    result.Data.McShopID = third.ShopID;
                    result.Data.DevShopID = third.ThirdPartyCode;
                }
            }
            result.Data.Mobile = SensitiveInfoTools.FilterData(BasicInfo.IsCheckSensitiveInfo, BasicInfo.DisableOutputMobile, cmsUser.Mobile);
            result.Data.RealName = cmsUser.RealName;
            result.Data.NickName = cmsUser.NickName;
            result.Data.Company = cmsUser.Company;
            result.Data.IdentityType = cmsUser.IdentityType;
            result.Data.OpenUserId = ou.OpenUserID;
            result.Data.UserToken = token.UserToken;
            var expires = token.EndTime - DateTime.Now;
            result.Code = (int)ClientCode.Success;
            result.Message = ClientCode.Success.Description();
            return result;
        }
    }
}
