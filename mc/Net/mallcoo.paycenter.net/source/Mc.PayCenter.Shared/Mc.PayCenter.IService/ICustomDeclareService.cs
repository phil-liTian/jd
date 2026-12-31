using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.CustomDeclare;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface ICustomDeclareService
    {
        /// <summary>
        /// 报关资料填写，需要业务订单已经支付成功
        /// 此接口会进行实际的报关，报关之后，请注意失败之后，系统依然会给一个失败通知到队列中
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<CustomDeclareOrderReponse>> CustomDeclareOrder(CustomDeclareOrderRequest request);
        /// <summary>
        /// 获取报关单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<GetCustomDeclareOrderInfoResponse>> GetCustomDeclareOrderInfo(GetCustomDeclareOrderInfoRequest request);
    }
}
