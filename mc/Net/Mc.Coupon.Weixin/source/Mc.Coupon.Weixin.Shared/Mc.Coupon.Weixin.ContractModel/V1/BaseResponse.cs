using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Mc.Coupon.Weixin.ContractModel.V1
{
    public class BaseResponse
    {
        /// <summary>
        /// 返回状态码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 返回状态描述
        /// </summary>
        public string message { get; set; }
        /// <summary>
        /// 网络状态码
        /// </summary>
        public HttpStatusCode StatusCode { get; set; }
    }
}