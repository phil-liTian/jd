using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Park.MP.WebSite
{
    /// <summary>
    /// igc停车优惠--每日上限优惠设置
    /// </summary>
    public class IGCDiscountRuleSettingParam
    {
        /// <summary>
        /// RuleID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 公休日时长限制--小时
        /// </summary>
        public int HolidayHourLimit { get; set; }

        /// <summary>
        /// 非公休日时长限制--小时
        /// </summary>
        public int UnHolidayHourLimit { get; set; }

        /// <summary>
        /// 智选
        /// </summary>
        public bool IsIntellegent { get; set; }
    }

    /// <summary>
    /// igc停车优惠--积分优惠设置
    /// </summary>
    public class IGCMallBonusRuleSettingParam
    {
        /// <summary>
        /// RuleID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 积分优惠配置
        /// </summary>
        public List<MallBonusRule> MallBonusRules { get; set; }
    }
}