using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 
    /// </summary>
    public static class ConfigHelper
    {
        /// <summary>
        /// 
        /// </summary>
        public static string ProjectPath = System.Configuration.ConfigurationManager.AppSettings["ProjectPath"];

        /// <summary>
        /// 任务调用时间
        /// </summary>
        public static int TaskTimes = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["TaskTimes"]);

        /// <summary>
        /// 订单超时时间 分钟
        /// </summary>
        public static int OrderTimeoutMinutes = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["timeoutminutes"]);

        /// <summary>
        /// 订单确认超时时间 天数
        /// </summary>
        public static int OrderAutoAcceptDay = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["OrderAutoAcceptDay"]);

        static ConfigHelper()
        {
            if (string.IsNullOrWhiteSpace(ProjectPath))
            {
                ProjectPath = AppDomain.CurrentDomain.BaseDirectory;
            }
        }

    }
}
