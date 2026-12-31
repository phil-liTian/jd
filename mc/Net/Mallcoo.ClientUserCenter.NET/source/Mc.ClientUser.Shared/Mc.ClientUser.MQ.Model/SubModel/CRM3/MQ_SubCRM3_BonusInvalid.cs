using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    /// <summary>
    /// 消费积分作废事件
    /// </summary>
    public class MQ_SubCRM3_BonusInvalid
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
        /// 触发积分上限类型(0:全部，1:消费积分，4:积分调整，10:新用户奖励积分，7:签到奖励积分，12:完善个人资料奖励，6:抽奖发放积分等)积分动作枚举
        /// </summary>
        public BonusAction bonusAction { get; set; }
       
        /// <summary>
        /// 描述(超上线原因)
        /// </summary>
        public string remark { get; set; }
    }
}
