using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc
{
    /// <summary>
    /// aigc相关配置
    /// </summary>
    public static class AigcConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string Base_Url = ConfigurationManager.AppSettings["Aigc_service"];

        /// <summary>
        /// 接口超市时间(s)
        /// </summary>
        public static int TimeOut = 90;

        /// <summary>
        /// 寄语的场景ID
        /// </summary>
        public static string Wishs_ScenarioIdNo = "yos_jy";

        /// <summary>
        /// 智能客服的场景ID
        /// </summary>
        public static string Chat_ScenarioIdNo = "yos_kf";
    }
}
