using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API.ContractModel
{
    /// <summary>
    /// 支付单响应
    /// </summary>
    public class GetPayOrderResponse : ResponseModel<GetPayOrderModel> { }

    public class GetPayOrderModel
    {
        /// <summary>
        /// 支付单号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 应用类型
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 订单详情地址
        /// </summary>
        public string DetailUrl { get; set; }
        /// <summary>
        /// 订单描述
        /// </summary>
        public string OrderDes { get; set; }
        /// <summary>
        /// 创建时间戳
        /// </summary>
        public int CreateTimestamp { get; set; }
        /// <summary>
        /// 过期时间戳
        /// </summary>
        public int ExpireTimestamp { get; set; }
        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int[] Channels { get; set; }
        /// <summary>
        /// 支付单状态
        /// </summary>
        public PayState PayState { get; set; }
        /// <summary>
        /// 扩展字段，用于展示各种订单信息
        /// </summary>
        public string ExtendStr { get; set; }
        /// <summary>
        /// 折扣信息
        /// </summary>
        public Dictionary<string,decimal> DiscountList { get; set; }
        /// <summary>
        /// 服务器时间戳
        /// </summary>
        public int ServerTimestamp { get; set; }
    }
}
