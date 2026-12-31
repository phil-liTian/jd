using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// webconfig配置
    /// </summary>
    public static class BusinessWebConfig
    {
        /// <summary>
        /// 京东融合收银台 所需BizKey
        /// </summary>
        public static readonly string JDMiniPay_BizKey = System.Configuration.ConfigurationManager.AppSettings["JDMiniPay_BizKey"];


        /// <summary>
        /// 公共库 vop或开普勒退款提醒
        /// </summary>
        public static string MallRefund_AlarmId = System.Configuration.ConfigurationManager.AppSettings["MallRefund_AlarmId"];

    }
}
