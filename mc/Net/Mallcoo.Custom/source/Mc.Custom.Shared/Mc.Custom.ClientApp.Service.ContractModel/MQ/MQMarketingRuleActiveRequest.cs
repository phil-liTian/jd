using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    public class MQMarketingRuleActiveRequest : MQBaseRequest<MQMarketingRuleActiveModel>, ISearchKey
    {

        public override string GetSearchKey()
        {
            return $"mid:{Data.MallID},planid:{Data.PlanID},uid:{Data.UserID}";
        }
    }

    public class MQMarketingRuleActiveModel : IMQMessageModel
    {
        /// <summary>
        /// 计划ID
        /// </summary>
        public long PlanID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime MarDate { get; set; }
        /// <summary>
        /// 次数
        /// </summary>
        public int SendCount { get; set; }
        /// <summary>
        /// 场景
        /// </summary>
        public string Sence { get; set; }
        /// <summary>
        /// 计划名称
        /// </summary>
        public string PlanName { get; set; }
        /// <summary>
        /// 事件code （ConsumeBonus|CRM会员消费积分，PointModify|积分变更）
        /// </summary>
        public string EventName { get; set; }
        /// <summary>
        /// 事件详情
        /// </summary>
        public List<PlanEvent> EventDetail { get; set; }
        public long GetMallID()
        {
            return MallID;
        }

        public long GetUID()
        {
            return UserID;
        }
    }
    public class PlanEvent
    {
        /// <summary>
        /// 
        /// </summary>
        public PlanData Data { get; set; }
        public long MallID { get; set; }
        public string ShopID { get; set; }
        public string TradeID { get; set; }
        /// <summary>
        /// 事件实际触发事件
        /// </summary>
        public DateTime RealEventTime { get; set; }
        /// <summary>
        /// IMS事件触发时间
        /// </summary>
        public DateTime EventTime { get; set; }
        public string MallName { get; set; }
        public string EventDateHour { get; set; }
        public string EventWeekDay { get; set; }
        public string EventDateWeek { get; set; }
        public string EventHoliday { get; set; }
        public string ConsumptionDate { get; set; }
        public DateTime ConsumptionDateFixed { get; set; }
        public bool IsEmpty { get; set; }
    }
    public class PlanData
    {
        /// <summary>
        /// 商户名称
        /// </summary>
        public string shopname { get; set; }
        public string shopname_group { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        public string shopCode { get; set; }
        public string shopCode_group { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public string shopID { get; set; }
        public string shopID_group { get; set; }
        /// <summary>
        /// 楼层
        /// </summary>
        public string shopFloorName { get; set; }
        public string shopFloorName_group { get; set; }
        /// <summary>
        /// 街区
        /// </summary>
        public string blockName { get; set; }
        public string blockName_group { get; set; }
        public string commercialtypename { get; set; }
        public string commercialtypename_group { get; set; }
        public string subcommercialtypename { get; set; }
        public string subcommercialtypename_group { get; set; }
        /// <summary>
        /// 积分渠道
        /// </summary>
        public string bonusChannel { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public string payment_amount { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string tradeID { get; set; }
        public string tradeSerialNo { get; set; }
        public string businessSource { get; set; }
        public string businessSourceData { get; set; }
        public string businessSourceID { get; set; }
        public string getBonus { get; set; }
        /// <summary>
        /// 当前积分值
        /// </summary>
        public string currentBonus { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public string mallID { get; set; }
        /// <summary>
        /// 工作日/周末
        /// </summary>
        public string eventDateWeek { get; set; }
        /// <summary>
        /// 节假日
        /// </summary>
        public string eventHoliday { get; set; }
        /// <summary>
        /// 小时
        /// </summary>
        public string eventDateHour { get; set; }
        /// <summary>
        /// 消费日期（相对）
        /// </summary>
        public string consumptionDate { get; set; }
        /// <summary>
        /// 消费日期（固定）
        /// </summary>
        public string consumptionDateFixed { get; set; }
        public string eventWeekDay { get; set; }
        /// <summary>
        /// 事件真实发生时间
        /// </summary>
        public string realEventTime { get; set; }
        /// <summary>
        /// 营销时间
        /// </summary>
        public string _eventTime { get; set; }
    }
}
