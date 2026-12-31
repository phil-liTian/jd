using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 等级变更事件
    /// </summary>
    public class MQGradeChange
    {
        /// <summary>
        /// 事件ID
        /// </summary>
        public long EventID { get; set; }
        /// <summary>
        /// 触发升级商场ID
        /// </summary>
        public long TriggerMallID { get; set; }
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID { get; set; }
        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }

        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public string TitleAfter { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整后）
        /// </summary>
        public long CardTypeAfterID { get; set; }

        /// <summary>
        /// 会员卡等级名称（调整前）
        /// </summary>
        public string TitleBefore { get; set; }
        /// <summary>
        /// 会员卡等级ID（调整前）
        /// </summary>
        public long CardTypeBeforeID { get; set; }
        /// <summary>
        /// 升降级时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 变动备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long? GradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级变更类型
        /// </summary>
        public GradeChangeType? GradeChangeType { get; set; }
        /// <summary>
        /// 等级变更记录ID
        /// </summary>
        public string GradeChangeID { get; set; }
        /// <summary>
        ///  业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
        /// </summary>
        public string BusinessName { get; set; }

        /// <summary>
        /// 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
        /// </summary>
        public string BusinessParameter { get; set; }

    }
}
