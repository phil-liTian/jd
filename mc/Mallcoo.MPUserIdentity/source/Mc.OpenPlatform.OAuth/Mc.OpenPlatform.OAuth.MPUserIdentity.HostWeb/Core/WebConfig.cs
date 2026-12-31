using System;
using System.Configuration;

namespace Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Core
{
    public static class WebConfig
    {
        /// <summary>
        /// Ticket失效时间(单位分钟)
        /// </summary>
        public static readonly int TicketFailTime = Convert.ToInt32(ConfigurationManager.AppSettings["TicketFailTime"].ToString());

        /// <summary>
        /// Token失效时间(单位天)AuthorizeLoginCookieName
        /// </summary>
        public static readonly int TokenFailTime = Convert.ToInt32(ConfigurationManager.AppSettings["TokenFailTime"].ToString());

        /// <summary>
        /// 授权登录Cookie名称
        /// </summary>
        public static readonly string AuthorizeLoginCookieName = ConfigurationManager.AppSettings["AuthorizeLoginCookieName"].ToString();
    }
}