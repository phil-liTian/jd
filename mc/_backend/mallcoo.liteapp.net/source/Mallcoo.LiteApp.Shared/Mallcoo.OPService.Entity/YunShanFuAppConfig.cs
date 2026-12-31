using System;
using Mallcoo.OPService.Entity;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.YunShanFu.Service.Entity
{
    /// <summary>
    /// 云闪付AppConfig
    /// 根据appId和appSecrect获取accessToken，accessToken过期时间为2小时
    /// </summary>
    [BsonIgnoreExtraElements]
    public class YunShanFuAppConfig : BaseCommonEntity
    {
        /// <summary>
        /// APPID（见云闪付后台小程序信息的APPID： 小程序应用的接入唯一标识, 用于联调云闪付小程序开放平台提供的开放能力使用）
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序应用ID（见云闪付后台小程序信息的小程序应用ID：标识唯一云闪付小程序应用）
        /// </summary>
        public string MiniApplicationID { get; set; }

        /// <summary>
        /// 密钥：secret 接入方密钥，获取 backendToken 时的签名因子。
        /// </summary>
        public string AppSecrect { get; set; }

        /// <summary>
        /// 对称密钥： symmetricKey 分配给接入方的对称密钥（3DES，16进制格式），用于后台敏感数据加/解密。
        /// </summary>
        public string SymmetricKey { get; set; }

        #region AccessToken

        /// <summary>
        /// 云闪付的backendToken
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// backendToken接口调用凭证超时时间，单位秒
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// AccessToken最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AccessTokenUpdateTime { get; set; }

        #endregion
    }
}
