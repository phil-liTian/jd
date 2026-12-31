using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP
{
    /// <summary>
    /// jdvop 相关基础配置
    /// </summary>
    public static class JDVOPConfig
    {

        /// <summary>
        /// 服务器url
        /// </summary>
        public static string ServerUrl => ConfigurationManager.AppSettings["jdvop_serverurl"];

        /// <summary>
        /// 应用Key
        /// </summary>
        public static string AppKey => ConfigurationManager.AppSettings["jdvop_appkey"];

        /// <summary>
        /// 应用密钥
        /// </summary>
        public static string AppSecret => ConfigurationManager.AppSettings["jdvop_appsecret"];

        /// <summary>
        /// 登录用户名
        /// </summary>
        public static string UserName => ConfigurationManager.AppSettings["jdvop_username"];

        /// <summary>
        /// 登录密码
        /// </summary>
        public static string Password => ConfigurationManager.AppSettings["jdvop_password"];


        /// <summary>
        /// RSA 公钥
        /// </summary>
        public static string RSAPublicKey => ConfigurationManager.AppSettings["jdvop_rsa_publickey"];

        /// <summary>
        /// RSA 私钥
        /// </summary>
        public static string RSAPrivateKey => ConfigurationManager.AppSettings["jdvop_rsa_privatekey"];

    }
}