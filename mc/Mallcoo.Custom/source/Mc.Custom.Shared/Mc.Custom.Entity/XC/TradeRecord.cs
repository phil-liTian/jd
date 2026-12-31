using Mc.Consume.Service.ContractModel;
using Mc.Custom.Enum;
using Mc.Custom.Enum.XC;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 消费流水
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TradeRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 小票交易编号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 小票类型 gg：购阿购 hd：海鼎
        /// </summary>
        public string BillType { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }

        /// <summary>
        /// 实际付款
        /// </summary>
        public double ReceivableAmount { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 小票流水号
        /// </summary>
        public string TicketNumber { get; set; }


        /// <summary>
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 积分数
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分状态
        /// </summary>
        public TradeRecordStatus Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public string Remark { get; set; }

        /// <summary>
        ///记录更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 订单优惠list
        /// </summary>
        public List<ConsumePromotion> ConsumePromotionList { get; set; }

        /// <summary>
        ///  Sku 明细
        /// </summary>
        public List<ConsumeSku> ConsumeSkuList { get; set; }
        /// <summary>
        /// 付费明细
        /// </summary>
        public List<ConsumePay> ConsumePayList { get; set; }

        public string UUID { get; set; }

        /// <summary>
        /// 轮询次数
        /// </summary>
        public int Count { get; set; } = 0;

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;
    }
}
