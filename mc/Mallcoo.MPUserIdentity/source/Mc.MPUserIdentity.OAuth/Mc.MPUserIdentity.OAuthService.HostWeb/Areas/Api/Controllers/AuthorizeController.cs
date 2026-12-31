using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Business.OAuth;
using Mc.MPUserIdentity.ContractModel.OAuth;
using Mc.MPUserIdentity.DataDict;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Filters;
using Mc.MPUserIdentity.OAuthService.HostWeb.Core;
using Mc.MPUserIdentity.OAuthService.HostWeb.Models;
using System;
using System.Web.Http;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Controllers
{
    #region 授权接口

    /// <summary>
    /// 授权接口
    /// </summary>
    [RequestDataVerification]
    public class AuthorizeController : BaseApiController
    {
        #region 获取Token和用户信息

        /// <summary>
        /// 获取Token和用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Result GetTokenAndUser([FromBody]APIParameters<string> apip)
        {
            wa = (WebApplication)this.ActionContext.ActionArguments["WA"];

            Result<UserModel> result = new Result<UserModel>();
            result.AppId = apip.AppId;

            if (string.IsNullOrWhiteSpace(apip.Data))
            {
                result.Code = Code.OAuthCodeEnum.TicketError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.TicketError)];
                result.GenerateSignature(wa.PrivateKey);
                return result;
            }

            TemporaryTicketBiz ttb = new TemporaryTicketBiz();
            //通过用户ID和应用ID获取票据信息
            TemporaryTicket tt = ttb.GetByTicket(apip.Data);
            //判断Ticket是否存在
            if (tt == null)
            {
                result.Code = Code.OAuthCodeEnum.TicketError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.TicketError)];
                result.GenerateSignature(wa.PrivateKey);
                return result;
            }

            CMSUser user = new UserBiz().GetMPUser(tt.UserID);
            //判断用户是否存在
            if (user == null)
            {
                result.Code = Code.OAuthCodeEnum.TicketError;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.TicketError)];
                result.GenerateSignature(wa.PrivateKey);
                return result;
            }

            //判断Ticket是否已经失效
            if ((DateTime.Now - tt.UpdateTime).Minutes > WebConfig.TicketFailTime)
            {
                result.Code = Code.OAuthCodeEnum.TicketExpired;
                result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.TicketExpired)];
                result.GenerateSignature(wa.PrivateKey);
                return result;
            }
            OAuthTokenBiz oatb = new OAuthTokenBiz();
            //通过用户ID和应用ID查询Token
            OAuthToken oat = oatb.Get(user.ID, wa.ID);
            //判断Token是否存在
            if (oat == null)
            {
                //创建Token
                oat = oatb.Add(new OAuthToken() { Token = Guid.NewGuid().ToString("N"), UserID = user.ID, WebApplicationID = wa.ID });
            }
            //判断Token是否已经失效
            if ((DateTime.Now - oat.UpdateTime).Days > WebConfig.TokenFailTime)
            {
                //重建Token
                oat.Token = oatb.Rebuilding(oat.Token);
            }

            OpenUserBiz ouz = new OpenUserBiz();
            //通过用户ID和应用ID查询OpenID
            OpenUser ou = ouz.Get(user.ID, wa.ID);
            //判断OpenID是否存在
            if (ou == null)
            {
                //不存在创建
                ou = ouz.Add(new OpenUser() { OpenId = Guid.NewGuid().ToString("N"), UserID = user.ID, WebApplicationID = wa.ID });
            }

            result.Code = Code.OAuthCodeEnum.Success;
            result.Message = OAuthDataDict.CodeErrorMsgDic[Convert.ToInt32(Code.OAuthCodeEnum.Success)];
            result.Data = new UserModel() { OpenId = ou.OpenId, Avatar = user.Avatar, City = user.City, NickName = user.NickName };
            result.GenerateSignature(wa.PrivateKey);

            return result;
        }

        #endregion
        
        #region 创建第三方授权登录Ticket

        /// <summary>
        /// 创建第三方授权登录Ticket
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private TemporaryTicket CreateTicket(CMSUser user)
        {
            //生成第三方授权登录Ticket
            TemporaryTicket tt = new TemporaryTicket();
            tt.Ticket = Guid.NewGuid().ToString("N");
            tt.UserID = user.ID;
            tt.WebApplicationID = wa.ID;
            //新增第三方授权登录Ticket
            return new TemporaryTicketBiz().Add(tt);
        }

        #endregion
    }

    #endregion
}
