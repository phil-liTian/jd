using System;

namespace Mc.Mall.MP.WebSite.Models.YunShanFu
{
    public class AppConfigViewModel
    {
        public bool IsAuthorized { get; set; }

        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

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

        /// <summary>
        /// RSA公私
        /// </summary>
        public string RSAPublicKey { get; set; }

        /// <summary>
        /// RSA私钥
        /// </summary>
        public string RSAPrivateKey { get; set; }
    }
}