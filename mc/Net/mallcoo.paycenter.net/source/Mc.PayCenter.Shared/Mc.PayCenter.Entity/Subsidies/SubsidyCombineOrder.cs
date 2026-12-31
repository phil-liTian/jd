using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Subsidies
{
    /// <summary>
    /// 补差聚合订单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyCombineOrder : IEntity<String>
    {
        /// <summary>
        /// 补差订单，注意补差订单可以进行重试
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 补差方商户号，用来缓存数据
        /// </summary>
        public string SPMchNo { get; set; }

        /// <summary>
        /// 补差收款方商户号，通联支付
        /// </summary>
        public string RecMchNo { get; set; }

        /// <summary>
        /// 补差收款方商户账号ID
        /// </summary>
        public long ShopMchId { get; set; }

        /// <summary>
        /// 补差订单总状态
        /// </summary>
        public SubsidyCombineStatus SubsidyCombineStatus { get; set; }

        /// <summary>
        /// 冗余的完成时间，不用做业务，只用作
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SubsidyCombineCompleteTime { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 可进行补差回退的金额
        /// </summary>
        public long CanReturnSubsidyAmount { get; set; }

        /// <summary>
        /// 补差描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 支付渠道补差订单号
        /// </summary>
        public string SubsidyOrderNo { get; set; }

        /// <summary>
        /// 是否已经重试补差了
        /// </summary>
        public bool IsRetried { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public long Version { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        /// <summary>
        /// 补差流水单号
        /// </summary>
        public string SubsidyProfitFlowId { get; set; }
    }
}
