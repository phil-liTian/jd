using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ThirdService.ContractModel
{
    /// <summary>
    /// 平安返回
    /// </summary>
    public class WecloudxResponse
    {
        /// <summary>
        /// 0为成功接收，其他为错误
        /// </summary>
        public int code;

        /// <summary>
        /// code为0时填success，其他情况为具体错误信息
        /// </summary>
        public string message;

        /// <summary>
        /// 原样返回
        /// </summary>
        public string request_id { get; set; }
    }
}
