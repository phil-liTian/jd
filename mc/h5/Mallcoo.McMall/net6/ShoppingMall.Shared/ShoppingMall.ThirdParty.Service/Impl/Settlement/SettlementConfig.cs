using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement
{
    /// <summary>
    /// 清结算中心配置
    /// </summary>
    public class SettlementConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string Base_Url => ConfigurationManager.AppSettings["Settlement_Service"];

        /// <summary>
        /// 清结算中心平台ID
        /// </summary>
        public static int CashPlatformID => int.Parse(ConfigurationManager.AppSettings["Settlement_CashPlatformID"]);

        /// <summary>
        /// VOP业务ID
        /// </summary>
        public static int CashBusinessID_VOP => int.Parse(ConfigurationManager.AppSettings["Settlement_CashBusinessID_VOP"]);

        /// <summary>
        /// 福禄业务ID
        /// </summary>
        public static int CashBusinessID_Fulu => int.Parse(ConfigurationManager.AppSettings["Settlement_CashBusinessID_Fulu"]);

        /// <summary>
        /// 橙券业务ID
        /// </summary>
        public static int CashBusinessID_ChengQuan => int.Parse(ConfigurationManager.AppSettings["Settlement_CashBusinessID_ChengQuan"]);

        /// <summary>
        /// 橙券服务商
        /// </summary>
        public static string ISPNOChengQuan => ConfigurationManager.AppSettings["Settlement_ISPNO_ChengQuan"];

    }
}
