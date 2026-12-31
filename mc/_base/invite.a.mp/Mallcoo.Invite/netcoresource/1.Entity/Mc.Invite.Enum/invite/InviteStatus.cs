using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Invite.Enum
{
    public enum InviteStatus
    {
        None = 0,

        [Description("下线")]
        offLine = 1,

        [Description("上线")]
        OnLine =2
    }

    public enum InviteRecordType
    {
        /// <summary>
        /// 
        /// </summary>
        None = 0,
        /// <summary>
        /// 邀请开卡绑卡
        /// </summary>
        [Description("邀请开卡绑卡")]
        OpenCard = 1,
        /// <summary>
        /// 邀请成为付费会员
        /// </summary>
        [Description("邀请成为付费会员")]
        MemberPlue = 2,
        /// <summary>
        /// 邀请绑定身份证
        /// </summary>
        [Description("邀请绑定身份证")]
        BindIDNum = 3,

        /// <summary>
        /// 
        /// </summary>
        [Description("企微邀新活动")]
        WXInvite = 4,

        
        /// <summary>
        /// 
        /// </summary>
        [Description("学生邀新活动")]
        StudentInvite = 5,
    }
    /// <summary>
    /// 邀请活动类型
    /// </summary>
    public enum InviteActivityType
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("定制邀请活动")]
        CustomInvite = 0,

        /// <summary>
        /// 
        /// </summary>
        [Description("标准产品邀请活动")]
        NomalInvite = 1,

        /// <summary>
        /// 
        /// </summary>
        [Description("标准产品邀新-企微邀新活动")]
        WXInvite = 2,


        /// <summary>
        /// 
        /// </summary>
        [Description("PaaS-学生邀新活动")]
        StudentInvite = 3,

    }

}
