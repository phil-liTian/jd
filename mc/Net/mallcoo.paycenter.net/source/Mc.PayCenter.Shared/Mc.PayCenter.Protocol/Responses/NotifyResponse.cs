using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 通知响应信息实体
    /// </summary>
    public class NotifyResponse:ResponseModel<int>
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
