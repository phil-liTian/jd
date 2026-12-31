using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// ISV配置信息
    /// </summary>
    public class ISVConfigInfo
    {
        /// <summary>
        /// 商户简称
        /// </summary>
        public string merchant_name { get; set; }

        /// <summary>
        /// 商户客服电话
        /// </summary>
        public string merchant_service_phone { get; set; }

        /// <summary>
        /// 签约支付宝账号
        /// </summary>
        public string account_no { get; set; }

        /// <summary>
        /// 接口信息集合
        /// </summary>
        public List<InterfaceInfo> interface_info_list { get; set; }

        /// <summary>
        /// 商户在停车平台首页露出的LOGO链接地址
        /// </summary>
        public string merchant_logo { get; set; }

        public ISVConfigInfo()
        {
            interface_info_list = new List<InterfaceInfo>();
        }
    }

    /// <summary>
    /// 接口信息
    /// </summary>
    public class InterfaceInfo
    {
        /// <summary>
        /// 接口名称 传入参数固定值:alipay.eco.mycar.parking.userpage.query
        /// </summary>
        public string interface_name { get; set; }

        /// <summary>
        /// 接口类型 传入参数固定值:interface_page
        /// </summary>
        public string interface_type { get; set; }

        /// <summary>
        /// SPI接口的调用地址url，协议必须为https，对整个url字符串必须进行UrlEncode编码。编码为UTF-8
        /// </summary>
        public string interface_url { get; set; }
    }
}
