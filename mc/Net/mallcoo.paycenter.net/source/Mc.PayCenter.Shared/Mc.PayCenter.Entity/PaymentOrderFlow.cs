using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 支付流水
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PaymentOrderFlow : IEntity<String>
    {
        /// <summary>
        /// 主键Key
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付渠道 
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 支付账号版本
        /// </summary>
        public int AccountVersion { get; set; }

        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 下单状态
        /// </summary>
        public PlaceOrderStatus Status { get; set; }
        /// <summary>
        /// 组件支付状态
        /// </summary>
        public ComponentPayStatus ComponentPayStatus { get; set; }

        /// <summary>
        /// 下单错误结果信息
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// 组件错误结果信息
        /// </summary>
        public string ComponentErrorMsg { get; set; }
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
