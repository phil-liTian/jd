using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDMiniPay
{
    /// <summary>
    /// 京东融合收银台配置
    /// </summary>
    public static class JDMiniPayConfig
    {

        /// <summary>
        /// 接口url
        /// </summary>
        public static string Service_Url = ConfigurationManager.AppSettings["JDMiniPay_Service"];

        /// <summary>
        /// 应用ID
        /// </summary>
        public static string AppID= ConfigurationManager.AppSettings["JDMiniPay_AppID"];

        /// <summary>
        /// 加密key
        /// </summary>
        public static string PrivateKey= ConfigurationManager.AppSettings["JDMiniPay_PrivateKey"];

        /// <summary>
        /// 订单类型
        /// </summary>
        public static string OrderType= ConfigurationManager.AppSettings["JDMiniPay_OrderType"];

        /// <summary>
        /// 业务类型
        /// </summary>
        public static string ToType = ConfigurationManager.AppSettings["JDMiniPay_ToType"];

        /// <summary>
        /// 京东pin
        /// </summary>
        public static string Pin = ConfigurationManager.AppSettings["JDMiniPay_Pin"];


    }
}
