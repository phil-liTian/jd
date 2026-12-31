using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_GradeChange
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 变更前卡等级（卡代码）
        /// </summary>
        public long beforeCardTypeId { get; set; }

        /// <summary>
        /// 变更后卡等级（卡代码）
        /// </summary>
        public long afterCardTypeId { get; set; }

        /// <summary>
        /// 变动备注
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long gradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级变更类型
        /// </summary>
        public int gradeChangeType { get; set; }

        /// <summary>
        /// 触发升降级商场
        /// </summary>
        public long triggerProjectId { get; set; }

        /// <summary>
        /// 变更类型（0为升级，1为降级） 必填
        /// </summary>
        public int changeType { get; set; }

        /// <summary>
        ///  变更时间（年-月-日 时：分：秒） 必填
        /// </summary>
        public DateTime changeTime { get; set; }
        /// <summary>
        /// 是否发送消息
        /// </summary>
        public bool isMessageSwitch { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime? sendTime { get; set; }

        /// <summary>
        /// 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
        /// </summary>
        public int businessType { get; set; }

        /// <summary>
        /// 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
        /// </summary>
        public string businessName { get; set; }

        /// <summary>
        /// 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
        /// </summary>
        public string businessParameter { get; set; }
    }
}