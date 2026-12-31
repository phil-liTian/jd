using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Response
{
    /// <summary>
    /// 响应基类
    /// </summary>
    public class ResponseBase : ModelBase
    {
        /// <summary>
        /// 	0表示成功，非0表示失败此字段是通信标识，非交易标识，交易是否成功需要查看 result_code 来判断
        /// </summary>
        [HttpParam("status")]
        public string Status { get; set; }

        /// <summary>
        /// 返回信息，如非空，为错误原因签名失败参数格式校验错误
        /// </summary>
        [HttpParam("message")]
        public string Message { get; set; }

        /// <summary>
        /// 0表示成功，非0表示失败
        /// </summary>
        [HttpParam("result_code")]
        public string ResultCode { get; set; }

        /// <summary>
        /// 参考错误码
        /// </summary>
        [HttpParam("err_code")]
        public string ErroCode { get; set; }

        /// <summary>
        /// 结果信息描述
        /// </summary>
        [HttpParam("err_msg")]
        public string ErrMsg { get; set; }

        /// <summary>
        /// 商户号，由平台分配
        /// </summary>
        [HttpParam("mch_id")]
        public string MchId { get; set; }

        /// <summary>
        /// 终端设备号
        /// </summary>
        [HttpParam("device_info")]
        public string DeviceInfo { get; set; }
    }
}
