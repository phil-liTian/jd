using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Business.OAuth;
using Mc.MPUserIdentity.Entity;
using Mc.OpenPlatform.ContractModel.OAuth;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Core;
using Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Models;
using Mc.Shared.Tools.DataConvertHandler;
using Mc.Shared.Tools.String;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Areas.Api.Controllers
{
    #region 授权登录相关接口

    /// <summary>
    /// 授权登录相关接口
    /// </summary>
    public class AuthorizeController : BaseApiController
    {
        #region 获取Token和用户信息

        /// <summary>
        /// 获取Token和用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Result GetTokenAndUser()
        {
            wa = (WebApplication)HttpContext.Current.Items["__WA"];
            APIParameters<string> apip = new BsonSerializeHandler().Deserialize<APIParameters<string>>((byte[])HttpContext.Current.Items["__Data"]);

            Result<UserModel> result = new Result<UserModel>();
            result.AppId = wa.AppId;

            //判断传入数据是否为空
            if (string.IsNullOrWhiteSpace(apip.Data))
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketError);
                return result;
            }

            //通过Ticket和站点ID获取临时票据信息
            OAuthTempTicket tt = new TemporaryTicketBiz().GetTicket(apip.Data);
            //判断Ticket是否存在
            if (tt == null)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketError);
                return result;
            }

            //通过用户ID查询用户信息
            CMSUser user = new UserBiz().GetUserByUIDAndIdentityType(tt.UserID);
            //判断用户是否存在
            if (user == null)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketError);
                return result;
            }

            //通过商场ID查询商场信息
            Mall mall = new SPMallBiz().GetMallByID(user.MallIDList[0]);
            //判断商场是否存在
            if(mall == null)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketError);
                return result;
            }

            //判断Ticket是否已经失效
            if ((DateTime.Now - tt.UpdateTime).Minutes > WebConfig.TicketFailTime)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketExpired);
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
            result.SetCodeAndMessge(Code.OAuthCodeEnum.Success);
            result.Data = new UserModel() { OpenId = ou.OpenId, Avatar = user.Avatar, City = user.City, NickName = user.NickName, Token = oat.Token, MallId = user.MallIDList[0], MallName = mall.Name };

            return result;
        }

        #endregion
    }

    #endregion
}
