using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    public class MQ_Sub_MemberDeRemind
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 当前等级ID
        /// </summary>
        public long CurrentGradeID { get; set; }

        /// <summary>
        /// 当前等级
        /// </summary>
        public string CurrentGrade { get; set; }

        /// <summary>
        /// 目标等级ID
        /// </summary>
        public long TargetGradeID { get; set; }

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
        public double ConditionValue { get; set; }
        /// <summary>
        /// 当前进度值
        /// </summary>
        public double CurrentValue { get; set; }
        /// <summary>
        /// 消息发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }
    }
}
