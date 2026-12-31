using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core
{
    /// <summary>
    /// WebConfig配置节点
    /// </summary>
    public class WebConfig
    {
        /// <summary>
        /// 当前站点URL
        /// </summary>
        public static readonly string SiteUrl = ConfigurationManager.AppSettings["SiteUrl"].ToString();

        /// <summary>
        /// 轻应用站点URL
        /// </summary>
        public static readonly string SiteUrl_Lapp = ConfigurationManager.AppSettings["SiteUrl_Lapp"].ToString();

        /// <summary>
        /// Ticket失效时间(单位分钟)
        /// </summary>
        public static readonly int TicketFailTime = Convert.ToInt32(ConfigurationManager.AppSettings["TicketFailTime"].ToString());

        /// <summary>
        /// Token失效时间(单位天)
        /// </summary>
        public static readonly int TokenFailTime = Convert.ToInt32(ConfigurationManager.AppSettings["TokenFailTime"].ToString());

        /// <summary>
        /// 授权登录Cookie名称
        /// </summary>
        public static readonly string AuthorizeLoginCookieName = ConfigurationManager.AppSettings["AuthorizeLoginCookieName"].ToString();

        /// <summary>
        /// Cookie域
        /// </summary>
        public static readonly string Domain = ConfigurationManager.AppSettings["Domain"].ToString();

        /// <summary>
        /// 获取Token或Ticket
        /// </summary>
        /// <returns></returns>
        public static string GetTokenOrTicket()
        {
            var guid1 = Guid.NewGuid();
            var guid2 = Guid.NewGuid();
            var token1 = Convert.ToBase64String(guid1.ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");
            var token2 = Convert.ToBase64String(guid2.ToByteArray()).TrimEnd('=').Replace("/", "_").Replace("+", "-");
            return (token1 + token2).Substring(0, 32);
        }
    }
}