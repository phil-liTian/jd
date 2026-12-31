using Mc.Tuan.API.ContractModel.Dto;
using System.Collections.Generic;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class DetailModel
    {
        /// <summary>
        /// 订单
        /// </summary>
        public OrderDto Order { get; set; }
        /// <summary>
        /// 退单
        /// </summary>
        public RefundOrderDto RefundOrder { get; set; }
        /// <summary>
        /// 订单详情集合
        /// </summary>
        public List<OrderItemDto> Orders { get; set; }
        /// <summary>
        /// 商场电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// MD5签名
        /// </summary>
        public string Sign { get; set; }
        /// <summary>
        /// 是否使用支付中心
        /// </summary>
        public bool NewPay { get; set; }

        public List<TuanGoodsInfoDto> GoodsInfos { get; set; }

        /// <summary>
        /// 商场是否开启买家留言
        /// </summary>
        public bool IsOpenBuyerMsg { get; set; }
    }

    /// <summary>
    /// 订单详情响应
    /// </summary>
    public class DetailResponse : ResponseModel<DetailModel>
    {
        
    }


}
