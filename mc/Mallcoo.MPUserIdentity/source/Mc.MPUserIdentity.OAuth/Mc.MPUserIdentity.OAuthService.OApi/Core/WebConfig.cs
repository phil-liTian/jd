using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.OAuthService.OApi.Core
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
    }
}