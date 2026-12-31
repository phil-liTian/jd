namespace Mc.PayCenter.Protocol.Responses
{
    public class PayNotifyResponse
    {
        /// <summary>
        /// 响应代码，为1时表示成功 
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// 响应消息
        /// </summary>
        public string Message { get; set; }
    }
}
