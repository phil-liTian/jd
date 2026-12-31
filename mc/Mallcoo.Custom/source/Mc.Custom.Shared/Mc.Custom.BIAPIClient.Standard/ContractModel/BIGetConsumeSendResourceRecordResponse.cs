using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    /// <summary>
    /// BI券追溯
    /// </summary>
    public class BIGetConsumeSendResourceRecordResponse : BIResponse
    {
        ///// <summary>
        ///// 状态，1为成功，其他为失败
        ///// </summary>
        //public int code { get; set; }
        ///// <summary>
        ///// 错误信息
        ///// </summary>
        //public string msg { get; set; }
        /// <summary>
        /// 结果总数量
        /// </summary>
        public int totalCount { get; set; }
        /// <summary>
        /// 结果列表
        /// </summary>
        public List<ConsumeSendResourceRecord> list { get; set; }
    }

    public class ConsumeSendResourceRecord
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectId { get; set; }

        /// <summary>
        /// 项目名称
        /// </summary>
        public string ProjectName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string UserCardId { get; set; }

        /// <summary>
        /// 会员卡级
        /// </summary>
        public string UserCardLevelName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 计划ID
        /// </summary>
        public long PlanId { get; set; }

        /// <summary>
        /// 计划名称
        /// </summary>
        public string PlanName { get; set; }

        /// <summary>
        /// 事件类型：消费满赠[Consume] 消费积分满赠[ConsumeBonus]
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// 计划选择的资源: 卡券[coupon] 短信[sms] 微信[wechat] 积分[integral] 多倍积分[pointsTimes] 满赠机会[bonusChance] 抽奖机会[lotteryChance] APP消息[appMsg] 微信图文[wechatMedia]
        /// </summary>
        public string[] PlanSelectedResources { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public double TotalAmount { get; set; }

        /// <summary>
        /// 事件记录列表
        /// </summary>
        public List<ConsumeEventRecord> EventRecords { get; set; }

        /// <summary>
        /// 券资源列表
        /// </summary>
        public List<ConsumeSendCoupon> Coupons { get; set; }

        /// <summary>
        /// 抽奖机会资源列表
        /// </summary>
        public ConsumeSendLotteryChance LotteryChance { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 当前触发的EventTime时间
        /// </summary>
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 当前触发的RealEventTime时间
        /// </summary>
        public DateTime RealEventTime { get; set; }
    }
    /// <summary>
    /// 抽奖机会
    /// </summary>
    public class ConsumeSendLotteryChance
    {
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 活动有效期开始时间
        /// </summary>
        public DateTime DisplayTimeBegin { get; set; }
        /// <summary>
        /// 活动有效期结束时间
        /// </summary>
        public DateTime DisplayTimeEnd { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
    }

    public class ConsumeSendCoupon
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponId { get; set; }

        /// <summary>
        /// 券规则编号 ex:KQ10166201808150001
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券规则名称 ex:5元停车券
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 成功数量
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败数量
        /// </summary>
        public int FailureCount { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 批次ID
        /// </summary>
        public string BatchID { get; set; }
    }

    public class ConsumeEventRecord
    {
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 周
        /// </summary>
        public string EventDateWeek { get; set; }

        /// <summary>
        /// 小时
        /// </summary>
        public string EventDateHour { get; set; }

        /// <summary>
        /// 天
        /// </summary>
        public string EventWeekDay { get; set; }

        /// <summary>
        /// 真实消费时间
        /// </summary>
        public DateTime RealEventTime { get; set; }

        /// <summary>
        /// MQ触发时间
        /// </summary>
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 店铺名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubcommercialTypeName { get; set; }

        /// <summary>
        /// 积分来源
        /// </summary>
        public string BonusChannel { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public string PaymentAmount { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 业务来源
        /// </summary>
        public string BusinessSource { get; set; }

        /// <summary>
        /// 业务来源Data
        /// </summary>
        public string BusinessSourceData { get; set; }
    }
}
