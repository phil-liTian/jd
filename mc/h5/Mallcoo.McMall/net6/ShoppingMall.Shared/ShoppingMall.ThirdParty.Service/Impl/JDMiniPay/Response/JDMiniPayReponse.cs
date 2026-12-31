using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDMiniPay.Response
{
    /// <summary>
    /// 京东融合收银台 微信支付返回结果
    /// </summary>
    public class JDMiniPayReponse
    {
        /// <summary>
        /// 状态码-satus=200，请求成功
        /// </summary>
        public string StatusCode { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 支付请求串，前端需要转成json取数据
        /// </summary>
        public string HttpUrl { get; set; }

        /// <summary>
        /// 错误码
        /// </summary>
        public string MessageCode { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string MessageInfo { get; set; }
    }
}
