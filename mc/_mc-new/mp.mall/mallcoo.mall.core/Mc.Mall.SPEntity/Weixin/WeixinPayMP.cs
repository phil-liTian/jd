using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 用于支付的微信公众号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinPayMp : BaseCommonOPEntity
    {
        /// <summary>
        /// 微信开放平台AppID
        /// </summary>
        public string sAppID { get; set; }
        /// <summary>
        /// 微信开放平台AppSecret
        /// </summary>
        public string sAppSecret { get; set; }

        /// <summary>
        /// 是否已经第三方授权
        /// </summary>
        public int IsAuthorized { get; set; }

        /// <summary>
        /// 微信支付AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 微信支付AppSecret
        /// </summary>
        public string AppSecret { get; set; }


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
        ///Access_Token最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Authorizer_Access_TokenUpdateTime;
    }
}
