using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 支付通知应用系统任务模型
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppNotifyTaskModel : TaskBase, IEntity<String>
    {
        /// <summary>
        /// Key 支付单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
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
        /// 通知地址
        /// </summary>
        public string NotifyUrl { get; set; }
        /// <summary>
        /// 通知域名
        /// </summary>
        public string NotifyHost { get; set; }
        /// <summary>
        /// 购买者
        /// </summary>
        public string Buyer { get; set; }

        /// <summary>
        /// 下次基础间隔秒数
        /// </summary>
        public int Interval { get; set; }

        public List<SubOrderNotity> SubOrderNotity { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrMsg { get; set; }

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
            return OrderNo;
        }
    }
    public class SubOrderNotity
    {
        /// <summary>
        /// 支付单订单号
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
