using MongoDB.Bson.Serialization.Attributes;

namespace Mallcoo.OPService.Entity.WxMini
{
    [BsonIgnoreExtraElements]
    public class WxMiniAppAuth : BaseCommonEntity
    {
        /// <summary>
        /// 绑定的商场
        /// </summary>
        public List<long> MallIDs { get; set; }
        /// <summary>
        /// 开发者的appid
        /// </summary>
        public string ISVAppID { get; set; }

        #region Token
        /// <summary>
        /// 授权方appid
        /// </summary>
        public string Authorizer_Appid { get; set; }

        /// <summary>
        /// 授权方令牌
        /// </summary>
        public string Authorizer_Access_Token { get; set; }

        /// <summary>
        /// 刷新令牌（在授权的公众号具备API权限时，才有此返回值），刷新令牌主要用于公众号第三方平台获取和刷新已授权用户的access_token
        /// </summary>
        public string Authorizer_Refresh_Token { get; set; }

        /// <summary>
        /// 应用授权令牌的有效时间（从接口调用时间作为起始时间），单位到秒
        /// </summary>
        public long ExpiresIn { get; set; }

        /// <summary>
        ///Token最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Authorizer_Access_TokenUpdateTime;

        /// <summary>
        /// ReflashToken是否已失效:true|失效(需重新授权)
        /// </summary>
        public bool IsReflashTokenInvalid { get; set; }
        #endregion

        #region domain
        /// <summary>
        /// 小程序服务器域名中的request域名(js post相关)
        /// </summary>
        public List<string> Requestdomain { get; set; }
        /// <summary>
        /// Wsrequest域名(socket域名)
        /// </summary>
        public List<string> WsrequestDomain { get; set; }
        /// <summary>
        /// upload
        /// </summary>
        public List<string> UploadDomain { get; set; }
        /// <summary>
        /// download域名
        /// </summary>
        public List<string> DownloadDomain { get; set; }


        /// <summary>
        /// 小程序业务域名(html相关)
        /// </summary>
        public List<string> WebviewDomain { get; set; }
        /// <summary>
        /// 小程序服务器域名状态，1|设置域名成功
        /// </summary>
        public int RequestdomainStatus { get; set; }
        /// <summary>
        /// 小程序业务域名，1|设置域名成功
        /// </summary>
        public int WebviewDomainStatus { get; set; }
        #endregion

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        #region 授权方的账号信息和授权信息

        /// <summary>
        /// 授权方的账号信息
        /// </summary>
        public AuthorizerInfo AuthorizerInfo { get; set; }

        /// <summary>
        /// 授权信息
        /// </summary>
        public AuthorizationInfo AuthorizationInfo { get; set; }

        #endregion
    }

}
