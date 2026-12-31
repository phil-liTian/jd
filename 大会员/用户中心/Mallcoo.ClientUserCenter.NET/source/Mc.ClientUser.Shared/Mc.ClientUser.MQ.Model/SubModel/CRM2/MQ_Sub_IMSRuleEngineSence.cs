using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    /// <summary>
    /// IMS规则引擎
    /// </summary>
    public class MQ_Sub_IMSRuleEngineSence
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 计划ID
        /// </summary>
        public long? PlanID { get; set; }
        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime? MarDate { get; set; }
        /// <summary>
        /// 多倍赠送次数
        /// </summary>
        public int? SendCount { get; set; }
        /// <summary>
        /// 场景（1|第三方应用，2|标识为异常用户，3|其他）（多个以英文逗号隔开）
        /// </summary>
        public string Sence { get; set; }
        /// <summary>
        /// 计划名称
        /// </summary>
        public string PlanName { get; set; }
        /// <summary>
        /// 事件code （ConsumeBonus|CRM会员消费积分，PointModify|积分变更），
        /// </summary>
        public string EventName { get; set; }
        /// <summary>
        /// 事件详情
        /// </summary>
        public List<IMSEventDetail> EventDetail { get; set; }
    }

    public class IMSEventDetail
    {
        /// <summary>
        /// 说明
        /// </summary>
        public IMSEventDetailData Data { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID{ get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 事件真实发生时间
        /// </summary>
        public DateTime? RealEventTime { get; set; }
        /// <summary>
        /// 营销时间
        /// </summary>
        public DateTime? EventTime { get; set; }
        /// <summary>
        /// 消费日期（相对）比如当日
        /// </summary>
        public string ConsumptionDate { get; set; }
        /// <summary>
        /// 消费日期（固定）
        /// </summary>
        public DateTime? ConsumptionDateFixed { get; set; }
        /// <summary>
        /// 当前积分值
        /// </summary>
        public double? CurrentBonus { get; set; }
    }

    public class IMSEventDetailData
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long? shopID { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string shopname { get; set; }
        /// <summary>
        /// 获得积分
        /// </summary>
        public double? getBonus { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public double? currentBonus { get; set; }
        /// <summary>
        /// 调整后积分
        /// </summary>
        public double? afterBonus { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public string bonusAction { get; set; }
        /// <summary>
        /// 积分渠道
        /// </summary>
        public string bonusChannel { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double? payment_amount { get; set; }
        /// <summary>
        /// 消费日期（固定）
        /// </summary>
        public DateTime? consumptionDateFixed { get; set; }
        /// <summary>
        ///交易流水号
        /// </summary>
        public string tradeSerialNo { get; set; }
        /// <summary>
        /// 业务来源
        /// </summary>
        public string businessSource { get; set; }
        /// <summary>
        /// 业务来源ID
        /// </summary>
        public string businessSourceID { get; set; }
        /// <summary>
        /// 业务来源数据
        /// </summary>
        public string businessSourceData { get; set; }
    }
}
