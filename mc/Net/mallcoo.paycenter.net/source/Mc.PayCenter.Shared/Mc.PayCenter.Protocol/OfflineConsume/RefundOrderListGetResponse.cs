using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 消费退单列表返回参数
    /// </summary>
    public class RefundOrderListGetResponse
    {
        /// <summary>
        /// 线下消费退单列表返回参数
        /// </summary>
        public List<OfflineConsumeRefundOrderEntity> RefundOrderList { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }
    }


    /// <summary>
    /// 线下消费订单实体
    /// </summary>
    public class OfflineConsumeRefundOrderEntity
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 渠道用户标识（微信openId以及支付宝userId）
        /// </summary>
        public string ChannelUserId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
 
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 消费总金额
        /// </summary>
        public string OrderAmount { get; set; }
        /// <summary>
        /// 消费总金额,以分为单位
        /// </summary>
        public long OrderCentAmount { get; set; }
        /// <summary>
        /// 退款交易单号
        /// </summary>
        public string RefundTradeNo { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public string RefundAmount { get; set; }

        /// <summary>
        /// 退款金额,以分为单位
        /// </summary>
        public long RefundCentAmount { get; set; }

        /// <summary>
        /// 处理状态,1:待同步,2:同步成功,3:同步失败
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public string RefundTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        ///失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
