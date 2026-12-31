using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    /// <summary>
    /// 积分超上线事件
    /// </summary>
    public class MQ_SubCRM3_BonusLimit
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 第三方CRM关联 TradeId
        /// </summary>
        public string refId { get; set; }

        /// <summary>
        /// 第三方CRM商户ID
        /// </summary>
        public long? shopId { get; set; }

        /// <summary>
        /// 本次触发值(积分Or次数)
        /// </summary>
        public string value { get; set; }
        /// <summary>
        /// 规则值(积分Or次数)
        /// </summary>
        public string ruleValue { get; set; }
        /// <summary>
        /// 触发积分上限类型(0:全部，1:消费积分，4:积分调整，10:新用户奖励积分，7:签到奖励积分，12:完善个人资料奖励，6:抽奖发放积分等)积分动作枚举
        /// </summary>
        public BonusAction bonusAction { get; set; }
        /// <summary>
        /// 当前积分类型(本笔)积分动作枚举
        /// </summary>
        public BonusAction curBonusAction { get; set; }
        /// <summary>
        /// 积分上限场景类型(1:商场，2:商户)
        /// </summary>
        public int limitSceneType { get; set; }
        /// <summary>
        /// 积分上限对象类型(1:商场Or商户，2:个人)
        /// </summary>
        public int limitObjType { get; set; }
        /// <summary>
        /// 积分上限动作类型(1:积分，2:次数)
        /// </summary>
        public int limitActionType { get; set; }
        /// <summary>
        /// 时间类型(1:每天，2:每月)
        /// </summary>
        public int limitTimeType { get; set; }
        /// <summary>
        /// 描述(超上线原因)
        /// </summary>
        public string remark { get; set; }
        ///// <summary>
        ///// 事件发生时间
        ///// </summary>
        //public DateTime CreateTime { get; set; }
    }
}
