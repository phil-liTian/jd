using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order
{
    /// <summary>
    /// 订单取消API 入参
    /// </summary>
    public class CPT_CancelOrderRequest : BaseRequest
    {
        /// <summary>
        /// 客户每次请求的唯一标识，用于单纯标识一次请求。
        /// </summary>
        public string traceId { get; set; }

        /// <summary>
        /// 客户端请求ip
        /// </summary>
        public string clientIp { get; set; }

        /// <summary>
        /// 客户id，客户唯一身份标识
        /// </summary>
        public long customerId { get; set; }

        /// <summary>
        /// 客户端请求端口
        /// </summary>
        public string clientPort { get; set; }

        /// <summary>
        /// 客户应用唯一标识
        /// </summary>
        public string appKey { get; set; }

        /// <summary>
        /// 渠道id，客户对应的细分渠道标识
        /// </summary>
        public long channelId { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 订单对应的下单账号
        /// </summary>
        public string pin { get; set; }

        /// <summary>
        /// 取消原因。1：订单不能按预计时间送达 2：其他渠道价格更低 3：该商品降价了 4：不想买了 5：其他原因 6：操作有误（商品、地址等选错） 7：商品无货 100：其他
        /// </summary>
        public long cancelReasonCode { get; set; }

        /// <summary>
        /// 取消类型。1：未支付取消 2：用户取消 3：风控取消
        /// </summary>
        public string cancelReasonType { get; set; }

        /// <summary>
        /// 取消类型。1：订单取消；2：订单拦截
        /// </summary>
        public long cancelType { get; set; }

        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }

    /// <summary>
    /// 订单创建api 回参
    /// </summary>
    public class CPT_CancelOrderResponse
    {
        /// <summary>
        /// 订单取消状态。同步接入取消申请，则状态1 ：取消失败 3：取消成功；异步接入取消申请，则状态 1：取消申请失败 3：取消申请成功（通过订单取消MQ获取取消是否成功的结果）
        /// </summary>
        public int cancelStatus { get; set; }
    }
}
