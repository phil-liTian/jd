namespace Mc.PayCenter.SDK.WxPay.WxResult
{
    public class WxPayInitalResult<T>
    {
        /// <summary>
        /// 返回结果
        /// </summary>
        public T RspData { get; set; }

        /// <summary>
        ///请求信息
        /// </summary>
        public string RequestInfo { get; set; }

        /// <summary>
        /// 响应信息
        /// </summary>
        public string ResponseInfo { get; set; }
    }
}
