using Mc.PayCenter.Entity.TaskModel;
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
    /// 线下消费积分任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineConsumeBonusTask:TaskBase,IAutoIncr<long>
    {
        /// <summary>
        /// 订单id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel PayChannel { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 外部门店号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 渠道 平安付为1，口碑为5，支付宝天猫云mall渠道8,微信商圈9,云闪付商圈：10
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundTime { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundAmount { get; set; }

        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }

        /// <summary>
        /// 外部商户订单号
        /// </summary>
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 是否完整订单
        /// </summary>
        public bool IsCompleted { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExtTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 通知状态
        /// </summary>
        public NotifyState State { get; set; }
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 下次执行间隔
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 消费订单Id
        /// </summary>
        public long ConsumeOrderId { get; set; }

        /// <summary>
        /// 退款消费订单Id
        /// </summary>
        public long RefundConsumeOrderId { get; set; }

        /// <summary>
        /// 渠道用户标识（微信openId以及支付宝userId）
        /// </summary>
        public string ChannelUserId { get; set; }
        /// <summary>
        /// 渠道辅助用户标识
        /// </summary>
        public string ChannelAssistUserId { get; set; }

        /// <summary>
        /// 积分倍数
        /// </summary>
        public string Multiplier { get; set; }

        public OffLineConsumeBonusTask()
        {
            ErrMsg = "";
            State = NotifyState.Watting;
            Interval = 15;
            NextExtTime = DateTime.Now.AddSeconds(5);
            RetryCount = 0;
        }

        public void IncreCount(NotifyState state = NotifyState.Watting)
        {
            Interval *= 2;
            if (Interval > 3600)
                Interval = 3600;
            NextExtTime = DateTime.Now.AddSeconds(Interval);
            RetryCount++;
            State = state;
        }

        public override string GetSerchKey()
        {
            return TradeNo;
        }
    }
}
