using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
                                                                     
namespace Mc.Content.ClientApp.WebApi.Util
{
    public static class Config
    {
        public const string SystemID = "mc-content-api";
        public const string SystemName = "内容管理客户端应用API";
        public static readonly string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }

        public static string ApiSiteUrl
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ApiSiteUrl"];
            }
        }
        /// <summary>
        /// homeAPI
        /// </summary>
        public static string HomeAPI
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Home_Api"];
            }
        }

        public static readonly string RabbitMq_Connection_String = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)];




        /// <summary>
        /// 接口
        /// </summary>
        public static string Customv3_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Customv3_Service"];

    }
}
