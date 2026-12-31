using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Util
{
    public static class Config
    {
        public const string SystemID = "Custom_MP";
        public const string SystemName = "定制站点后台";

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }

        public static string SiteDomain_CardVoucherMP
        {

            get
            {
                return ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];
            }
        }

        public static string ContentService
        {

            get
            {
                return ConfigurationManager.AppSettings["ContentService"];
            }
        }
    }
}