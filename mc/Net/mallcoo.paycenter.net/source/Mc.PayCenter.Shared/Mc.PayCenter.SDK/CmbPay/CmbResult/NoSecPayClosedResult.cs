using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 关闭支付协议的免密支付功能
    /// </summary>
    public class NoSecPayClosedResult
    {
        /// <summary>
        /// 处理结果,SUC0000：请求处理成功  其他：请求处理失败(不能仅以该字段判断订单成功)
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }
        /// <summary>
        /// 处理结果返回码的描述信息
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 响应时间,银行返回该数据的时间 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }
        /// <summary>
        /// 原样返回商户做请求时的流水号，全局唯一
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }
        /// <summary>
        /// 银行处理本请求的流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }
    }
}
