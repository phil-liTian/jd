using Mc.MPUserIdentity.Business.OAuth;
using Mc.OpenPlatform.Business.LappUser;
using Mc.OpenPlatform.ContractModel.OAuth;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.LappUser;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Models;
using Mc.Shared.Tools.DataConvertHandler;
using Raven.Serializer;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Collections.Generic;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Controllers
{
    #region 授权登录相关接口

    /// <summary>
    /// 授权登录相关接口
    /// </summary>
    public class AuthorizeController : BaseApiController
    {
        private static IDataSerializer iSerializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);

        #region 获取Token和用户信息

        /// <summary>
        /// 获取Token和用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Result GetTokenAndUser()
        {
            wa = (WebApplication)HttpContext.Current.Items["__WA"];
            //APIParameters<string> apip = new BsonSerializeHandler().Deserialize<APIParameters<string>>((byte[])HttpContext.Current.Items["__Data"]);
            //APIParameters<string> apip = iSerializer.Deserialize<APIParameters<string>>((byte[])HttpContext.Current.Items["__Data"]);
            APIParameters<string> apip = Newtonsoft.Json.JsonConvert.DeserializeObject<APIParameters<string>>(HttpContext.Current.Items["__Data"].ToString());

            Result<UserModel> result = new Result<UserModel>();
            result.AppId = wa.AppId;

            //判断传入数据是否为空
            if (string.IsNullOrWhiteSpace(apip.Data))
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketError);
                return result;
            }

            //通过Ticket和站点ID获取临时票据信息
            OAuthTempTicket tt = new TemporaryTicketBiz().GetTicket(apip.Data, 2);
            //判断Ticket是否存在
            if (tt == null)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TicketError);
                return result;
            }

            //通过用户ID获取用户信息
            User user = new UserBiz().GetById(tt.UserID);
            if (user == null)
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
                oat = oatb.Add(new OAuthToken() { Token = WebConfig.GetTokenOrTicket(), UserID = user.ID, WebApplicationID = wa.ID });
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
                ou = ouz.Add(new OpenUser() { OpenId = WebConfig.GetTokenOrTicket(), UserID = user.ID, WebApplicationID = wa.ID });
            }
            result.SetCodeAndMessge(Code.OAuthCodeEnum.Success);
            result.Data = new UserModel() { OpenId = ou.OpenId, Avatar = user.Avatar, NickName = user.NickName, Token = oat.Token, MallId = user.MallID };

            return result;
        }

        #endregion

        #region 通过Token获取用户信息

        /// <summary>
        /// 通过Token获取用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Result GetUser()
        {
            wa = (WebApplication)HttpContext.Current.Items["__WA"];
            //APIParameters<string> apip = iSerializer.Deserialize<APIParameters<string>>((byte[])HttpContext.Current.Items["__Data"]);
            APIParameters<string> apip = Newtonsoft.Json.JsonConvert.DeserializeObject<APIParameters<string>>(HttpContext.Current.Items["__Data"].ToString());
            Result<UserModel> result = new Result<UserModel>();
            result.AppId = wa.AppId;

            //判断Token是否为空
            if (string.IsNullOrWhiteSpace(apip.Data))
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TokenError);
                return result;
            }

            OAuthTokenBiz oatb = new OAuthTokenBiz();
            var oat = oatb.Get(apip.Data);
            //判断Token是否正确
            if (oat == null)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TokenError);
                return result;
            }

            //判断Token是否已经失效
            if ((DateTime.Now - oat.UpdateTime).Days > WebConfig.TokenFailTime)
            {
                //重建Token
                oat.Token = oatb.Rebuilding(oat.Token);
            }
            //通过用户ID获取用户信息
            User user = new UserBiz().GetById(oat.UserID);
            if (user == null)
            {
                result.SetCodeAndMessge(Code.OAuthCodeEnum.TokenError);
                return result;
            }

            OpenUserBiz ouz = new OpenUserBiz();
            //通过用户ID和应用ID查询OpenID
            OpenUser ou = ouz.Get(user.ID, wa.ID);
            //判断OpenID是否存在
            if (ou == null)
            {
                //不存在创建
                ou = ouz.Add(new OpenUser() { OpenId = WebConfig.GetTokenOrTicket(), UserID = user.ID, WebApplicationID = wa.ID });
            }
            result.SetCodeAndMessge(Code.OAuthCodeEnum.Success);
            user.Avatar = Mc.Web.Util.ImageUtility.GetPhotoByUrl(user.Avatar, 200, 200, Web.Util.PhotoResizeTypeEnum.Scaling);
            result.Data = new UserModel() { OpenId = ou.OpenId, Avatar = user.Avatar, NickName = user.NickName, Token = oat.Token, MallId = user.MallID };

            return result;
        } 

        #endregion
    }

    #endregion
}
