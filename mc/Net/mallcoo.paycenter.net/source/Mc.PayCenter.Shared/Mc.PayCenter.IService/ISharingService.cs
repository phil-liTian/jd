using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Sharing.request;
using Mc.PayCenter.Protocol.Sharing.result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface ISharingService
    {
        /// <summary>
        /// 完结分账接口即将分账金额全部解冻，注意这个接口调用之后，在调用请求分账会失败
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<SharingFinishOrderResult>> SharingFinishOrder(SharingFinishOrderRequest request);

        /// <summary>
        /// 分账金额全部解冻、补差金额解冻、收款分账解冻、抽佣分账解冻
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<UnfreezeSharingOrderResult>> UnfreezeSharingOrder(UnfreezeSharingOrderRequest request);


        Task<PayResponse<AsyncShareOrderResult>> AsyncCreateShareOrder(AsyncShareOrderRequest request);

        /// <summary>
        /// 创建分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<AddShopPayAccountResult>> AddSharePayAccount(AddShopPayAccountRequest request);

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ActiveShareReceiverResult>> ActiveShareReceiver(ActiveShareReceiverRequest request);
    }
}
