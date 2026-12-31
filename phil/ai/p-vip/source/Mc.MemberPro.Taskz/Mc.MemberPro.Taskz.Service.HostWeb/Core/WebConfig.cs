using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.Taskz.Service.HostWeb.Core
{
    public class WebConfig
    {
        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "ts.vip.task";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "付费会员任务站点";

        /// <summary>
        /// 环境类型
        /// </summary>
        public static string EnvironmentType => Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetSection("Tracing").GetValue<string>("Environment");

    }
}