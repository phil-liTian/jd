using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// UpdateGradeInformParam
    /// </summary>
    public class UpdateGradeInformParam
    {
        /// <summary>
        /// 第三方会员ID（crm会员ID）
        /// </summary>
        public string ThirdPartyCardID { get; set; }

        /// <summary>
        /// 变更前卡等级（卡代码）
        /// </summary>
        public string BeforeCardCode { get; set; }

        /// <summary>
        /// 变更后卡等级（卡代码）
        /// </summary>
        public string AfterCardCode { get; set; }

        /// <summary>
        /// 变更类型（0为升级，1为降级）
        /// </summary>
        public int ChangeType { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        public DateTime ChangeTime { get; set; }

        /// <summary>
        /// 变更备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long? GradeChangeRuleID { get; set; }

        /// <summary>
        /// 升降级变更类型：1代表自动升降级，2代表手工调整
        /// </summary>
        public GradeChangeType? GradeChangeType { get; set; }

        /// <summary>
        /// 等级变更记录ID
        /// </summary>
        public string GradeChangeID { get; set; }
        /// <summary>
        /// 触发升级商场ID
        /// </summary>
        public long TriggerMallID { get; set; }

        /// <summary>
        /// 是否发送消息
        /// </summary>
        public bool IsMessageSwitch { get; set; }

        /// <summary>
        /// 发送时间（格式是：yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public DateTime? SendTime { get; set; }
        /// <summary>
        /// 业务类型：0-未设置，1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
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
