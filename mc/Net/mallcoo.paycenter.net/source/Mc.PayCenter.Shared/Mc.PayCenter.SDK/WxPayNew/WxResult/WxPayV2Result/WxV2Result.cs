using Mc.PayCenter.SDK.WxPayNew.WxRequest;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult
{
    public class WxV2Result : WxPayV2Model
    {
        /// <summary>
        /// 返回状态码
        /// </summary>
        [HttpParam("return_code")]
        public string return_code { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        [HttpParam("return_msg")]
        public string return_msg { get; set; }
        /// <summary>
        /// 业务结果
        /// </summary>
        [HttpParam("result_code")]
        public string result_code { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        [HttpParam("err_code")]
        public string err_code { get; set; }
        /// <summary>
        /// 错误代码描述
        /// </summary>
        [HttpParam("err_code_des")]
        public string err_code_des { get; set; }
    }
}
