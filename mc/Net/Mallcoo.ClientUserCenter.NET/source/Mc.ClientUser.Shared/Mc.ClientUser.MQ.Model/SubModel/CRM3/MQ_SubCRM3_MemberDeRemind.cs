using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_SubCRM3_MemberDeRemind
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
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 当前等级
        /// </summary>
        public string currentGrade { get; set; }

        /// <summary>
        /// 目标等级
        /// </summary>
        public string targetGrade { get; set; }

        /// <summary>
        /// 降级时间
        /// </summary>
        public DateTime gradeDownTime { get; set; }

        /// <summary>
        /// 降级规则描述
        /// </summary>
        public string desc { get; set; }
        /// <summary>
        /// 降级条件值
        /// </summary>
        public double conditionValue { get; set; }
        /// <summary>
        /// 当前进度值
        /// </summary>
        public double currentValue { get; set; }
        /// <summary>
        /// 消息发送时间
        /// </summary>
        public DateTime? sendTime { get; set; }
    }
}
