using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class AppRefundNotifyTaskModel: TaskBase, IEntity<String>
    {
        /// <summary>
        /// Key 自动生成
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 支付中心退款ID
        /// </summary>
        public string RefundId { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        
        /// <summary>
        /// 是否退款成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 第三方退款单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 退款渠道
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 下次通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextNotifyTime { get; set; }
        /// <summary>
        /// 通知状态
        /// </summary>
        public NotifyState State { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        


        public string NotifyUrl { get; set; }
        public string NotifyHost { get; set; }
        public int Interval { get; set; }


        public void SetHost(string host, string env)
        {
            if (string.IsNullOrEmpty(host))
                return;
            NotifyHost = host.Replace("{env}", GetEnv(env));
        }
        string GetEnv(string env)
        {
            switch (env)
            {
                case "1":
                    return "-p";
                case "2":
                    return "";
                default:
                    return "-t";
            }
        }
        public override string GetSerchKey()
        {
            return RefundId;
        }
    }
}
