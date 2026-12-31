using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Configs
{
    public static class Config
    {
        public const string SystemID = "Custom_ReceiveFullGift_Service";
        public const string SystemName = "定制站点 领取式满赠报表服务";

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

        //public static string ApiSiteUrl
        //{
        //    get
        //    {
        //        return ConfigurationManager.AppSettings["ApiSiteUrl"];
        //    }
        //}

        public static string BIApiUrl
        {
            get
            {
                return ConfigurationManager.AppSettings["BIApiUrl"];
            }
        }

        public static string MySQL_ConnectionString
        {
            get
            {
                return ConfigurationManager.AppSettings["MySQL_ConnectionString"];
            }
        }

        public static string IMSSend
        {
            get
            {
                return ConfigurationManager.AppSettings["IMSSend"];
            }
        }
    }
}
