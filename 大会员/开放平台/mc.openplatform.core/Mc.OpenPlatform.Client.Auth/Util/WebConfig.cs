using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.Client.Auth.Util
{
    internal class WebConfig
    {
        /// <summary>
        /// Service_Open
        /// </summary>        
        internal static readonly string Service_Open = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_Open"];

        /// <summary>
        /// 应用ID
        /// </summary>
        internal static readonly string AppID = string.Empty;

        /// <summary>
        /// 公钥
        /// </summary>
        internal static readonly string PublicKey = string.Empty;

        /// <summary>
        /// 基础信息
        /// </summary>
        internal static readonly string BasicInfo = string.Empty;

        /// <summary>
        /// 时间戳(格式yyyyMMddHHmmss)
        /// </summary>
        internal static readonly string TimeStamp = string.Empty;

        /// <summary>
        /// 签名字符串
        /// </summary>
        internal static readonly string Sign = string.Empty;
        /// <summary>
        /// 商场ID
        /// </summary>
        internal static readonly string MallID = string.Empty;
        /// <summary>
        /// 传入数据
        /// </summary>
        internal static readonly string Mc_JsonData = string.Empty;

        /// <summary>
        /// 是否重定向
        /// </summary>
        internal static readonly string IsRedirect = string.Empty;

    }
}