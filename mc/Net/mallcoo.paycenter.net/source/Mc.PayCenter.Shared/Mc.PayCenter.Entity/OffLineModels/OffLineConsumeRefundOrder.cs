using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.OffLineModels
{
    /// <summary>
    /// 线下消费退单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineConsumeRefundOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 所属平台类型
        /// </summary>
        public OffLinePlatformType PlatformType { get; set; }
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel PayChannel { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道商场Id
        /// </summary>
        public string ChannelMallId { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 消费总金额
        /// </summary>
        public long OrderAmount { get; set; }

        /// <summary>
        /// 退款交易单号
        /// </summary>
        public string RefundTradeNo { get; set; }
        /// <summary>
        /// 退款金额(分)
        /// </summary>
        public long RefundAmount { get; set; }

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
        /// 平台产品类型
        /// </summary>
        public OffLineProductType ProductType { get; set; }

        /// <summary>
        /// 线下积分提交类型
        /// </summary>
        public OffLineCommitType CommitType { get; set; }

        /// <summary>
        /// 处理状态，0：未同步，1：同步成功，2：  同步失败
        /// </summary>
        public OffLineSyncStatus Status { get; set; }

        /// <summary>
        ///失败原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 进件账号扩展信息
        /// </summary>
        public MongoDB.Bson.BsonDocument OffLineChannelExt { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
