using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Service.DICT
{
    /// <summary>
    /// 满赠各类型
    /// </summary>
    public static class DataDict_Incentive
    {
        /// <summary>
        /// 活动层级类型
        /// </summary>
        public readonly static Dictionary<LevelType, string> LevelTypeDict = new Dictionary<LevelType, string>()
        {
            {LevelType.None, "不限"},
            {LevelType.Mall, LevelType.Mall.Description()},
            {LevelType.Group, LevelType.Group.Description()}
        };

        /// <summary>
        /// 规则层级类型
        /// </summary>
        public readonly static Dictionary<RuleLevelType, string> RuleLevelTypeDict = new Dictionary<RuleLevelType, string>()
        {
            {RuleLevelType.Mall, RuleLevelType.Mall.Description()},
            {RuleLevelType.Shop, RuleLevelType.Shop.Description()},
            {RuleLevelType.YeTai, RuleLevelType.YeTai.Description()},
            {RuleLevelType.Street, RuleLevelType.Street.Description()}
        };

        /// <summary>
        /// 规则层级类型 - 集团层
        /// </summary>
        public readonly static Dictionary<RuleLevelType, string> GroupRuleLevelTypeDict = new Dictionary<RuleLevelType, string>()
        {
            {RuleLevelType.Mall, "全部商户"},
            {RuleLevelType.Shop, "部分商户"},
            {RuleLevelType.YeTai, "部分业态"}
        };

        /// <summary>
        /// 参与次数限制类型
        /// </summary>
        public readonly static Dictionary<JoinCountLimitType, string> JoinCountLimitTypeDict = new Dictionary<JoinCountLimitType, string>()
        {
            {JoinCountLimitType.Infinite, JoinCountLimitType.Infinite.Description()},
            {JoinCountLimitType.Everyday, JoinCountLimitType.Everyday.Description()},
            {JoinCountLimitType.Activity, JoinCountLimitType.Activity.Description()}
        };

        /// <summary>
        /// 领取限制
        /// </summary>
        public readonly static Dictionary<ReceiveLimitType, string> ReceiveLimitTypeDict = new Dictionary<ReceiveLimitType, string>()
        {
            {ReceiveLimitType.Infinite, ReceiveLimitType.Infinite.Description()},
            {ReceiveLimitType.PerPersonPerTimeOne, ReceiveLimitType.PerPersonPerTimeOne.Description()},
            {ReceiveLimitType.PerPersonPerTimeQuantity,ReceiveLimitType.PerPersonPerTimeQuantity.Description()}
        };

        /// <summary>
        /// 发放状态
        /// </summary>
        public readonly static Dictionary<OrderSendStateType, string> OrderSendStateTypeDict = new Dictionary<OrderSendStateType, string>()
        {
            {OrderSendStateType.SendLater, OrderSendStateType.SendLater.Description()},
            {OrderSendStateType.Sending, OrderSendStateType.Sending.Description()},
            {OrderSendStateType.SendSuccess, OrderSendStateType.SendSuccess.Description()},
            {OrderSendStateType.SendFail, OrderSendStateType.SendFail.Description()},
            {OrderSendStateType.PartialSuccess, OrderSendStateType.PartialSuccess.Description()},
        };

        /// <summary>
        /// 参与活动小票
        /// </summary>
        public readonly static Dictionary<JoinActivityTicket, string> JoinActivityTicketDict = new Dictionary<JoinActivityTicket, string>()
        {
            {JoinActivityTicket.Ticket_ActivityPeriod, JoinActivityTicket.Ticket_ActivityPeriod.Description()},
            {JoinActivityTicket.Ticket_CurrentDay, JoinActivityTicket.Ticket_CurrentDay.Description()},
        };

    }
}
