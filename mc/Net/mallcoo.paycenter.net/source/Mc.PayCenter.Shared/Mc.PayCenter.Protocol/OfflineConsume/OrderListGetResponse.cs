using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{


    /// <summary>
    /// 消费订单列表返回参数
    /// </summary>
    public class OrderListGetResponse
    {
        /// <summary>
        /// 线下消费订单列表返回参数
        /// </summary>
        public List<OfflineConsumeOrderEntity> OrderList { get; set; }
        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }
    }

    /// <summary>
    /// 线下消费订单实体
    /// </summary>
    public class OfflineConsumeOrderEntity
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 所属平台类型
        /// </summary>
        public int PlatformType { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public string PlatformDesc { get; set; }
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 平台产品类型
        /// </summary>
        public int ProductType { get; set; }

        /// <summary>
        /// 平台产品描述
        /// </summary>
        public string ProductDesc { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道商场Id
        /// </summary>
        public string ChannelMallId { get; set; }

        /// <summary>
        /// 渠道用户标识（微信openId以及支付宝userId）
        /// </summary>
        public string ChannelUserId { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 渠道商户Id
        /// </summary>
        public string ChannelShopId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 消费项Id
        /// </summary>
        public string ConsumeItemId { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// 消费金额,以分为单位
        /// </summary>
        public long CentAmount { get; set; }

        /// <summary>
        /// 退款金额合计
        /// </summary>
        public string RefundTotalAmount { get; set; }

        /// <summary>
        /// 退款金额合计,以分为单位
        /// </summary>
        public long RefundTotalCentAmount { get; set; }

        /// <summary>
        /// 退款笔数
        /// </summary>
        public int RefundCount { get; set; }

        /// <summary>
        /// 处理状态,1:待同步,2:同步成功,3:同步失败
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public string TradeTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        ///提交类型
        /// </summary>
        public int CommitType { get; set; }

        /// <summary>
        ///提交类型描述
        /// </summary>
        public string CommitTypeDesc { get; set; }
        /// <summary>
        ///失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
