using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.ExpressService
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
        /// 回调地址
        /// </summary>
        public static string CallBackUrl = System.Configuration.ConfigurationManager.AppSettings["callbackurl"];

        static ConfigHelper()
        {
            if (string.IsNullOrWhiteSpace(ProjectPath))
            {
                ProjectPath = AppDomain.CurrentDomain.BaseDirectory;
            }
        }

    }
}
