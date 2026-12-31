using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Lib
{
    public static class Config
    {
        public static readonly string SystemID = "Mall_ClientApp_API";
        public static readonly string SystemName = "商场客户端应用API";
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];

        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];


    }
}
