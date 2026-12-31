using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 支付参数历史记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayParamsHistory : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付订单Id
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 发起参数
        /// </summary>
        public string RequestInfo { get; set; }
        /// <summary>
        /// 响应参数
        /// </summary>
        public string ResponseInfo { get; set; }
        /// <summary>
        /// 支付渠道 
        /// </summary>
        public int Channel { get; set; }
    }
}
