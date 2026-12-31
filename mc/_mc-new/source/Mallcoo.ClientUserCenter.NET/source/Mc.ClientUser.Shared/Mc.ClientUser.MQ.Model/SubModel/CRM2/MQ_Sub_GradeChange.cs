using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_Sub_GradeChange
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 触发升级商场ID
        /// </summary>
        public long TriggerMallID { get; set; }
        /// <summary>
        /// 变更前卡等级（卡代码）
        /// </summary>
        public string BeforeCardCode { get; set; }

        /// <summary>
        /// 变更后卡等级（卡代码）
        /// </summary>
        public string AfterCardCode { get; set; }
        /// <summary>
        /// 变更类型（0为升级，1为降级） 必填
        /// </summary>
        public int ChangeType { get; set; }

        /// <summary>
        ///  变更时间（年-月-日 时：分：秒） 必填
        /// </summary>
        public DateTime ChangeTime { get; set; }

        /// <summary>
        ///  变更备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long? GradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级变更类型：1代表自动升降级，2代表手工调整
        /// </summary>
        public GradeChangeType? GradeChangeType { get; set; }

        /// <summary>
        /// 是否发送消息
        /// </summary>
        public bool IsMessageSwitch { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }
    }
}