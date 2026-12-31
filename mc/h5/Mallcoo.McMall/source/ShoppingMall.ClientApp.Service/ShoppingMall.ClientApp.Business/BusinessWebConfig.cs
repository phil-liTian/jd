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

    }
}
