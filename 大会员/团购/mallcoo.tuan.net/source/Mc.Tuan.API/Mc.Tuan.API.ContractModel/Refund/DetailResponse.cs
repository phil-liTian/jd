using Mc.Tuan.API.ContractModel.Dto;

namespace Mc.Tuan.API.ContractModel.Refund
{
    public class DetailModel
    {
        /// <summary>
        /// 订单详情
        /// </summary>
        public OrderItemDetailDto OrderItemDetail { get; set; }
        /// <summary>
        /// 退款记录
        /// </summary>
        public RefundOrderDto RefundOrder { get; set; }
        /// <summary>
        /// 客服电话
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 支付中心支付单是否已创建
        /// </summary>
        public bool PayOrderCreated { get; set; }
    }

    /// <summary>
    /// 退款订单响应
    /// </summary>
    public class DetailResponse : ResponseModel<DetailModel>
    {
        
    }
}
