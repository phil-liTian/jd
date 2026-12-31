using Mc.PayCenter.Entity.TaskModel;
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
    /// 支付完成处理任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayCompletedHandleTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// Key
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付内容
        /// </summary>
        public string PaymentContent { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 订单详情页地址
        /// </summary>
        public string OrderUrl { get; set; }
        /// <summary>
        /// 应用类型
        /// </summary>
        public string AppType { get; set; }
        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 银行类型
        /// </summary>
        public int PayBankType { get; set; }
        /// <summary>
        /// 银行名称
        /// </summary>
        public string BankInfo { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        public override string GetSerchKey()
        {
            return OrderId;
        }

    }
}
