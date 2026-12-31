using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message
{
    public class GradeDownParam : BaseParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 当前等级
        /// </summary>
        public string CurrentGrade { get; set; }

        /// <summary>
        /// 目标等级
        /// </summary>
        public string TargetGrade { get; set; }

        /// <summary>
        /// 降级时间
        /// </summary>
        public DateTime GradeDownTime { get; set; }

        /// <summary>
        /// 降级规则描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 降级条件值
        /// </summary>
        public string ConditionValue { get; set; }
        /// <summary>
        /// 当前进度值
        /// </summary>
        public string CurrentValue { get; set; }
        /// <summary>
        /// 消息发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }
    }
}
