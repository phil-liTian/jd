using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.invite
{
    /// <summary>
    /// 邀请记录状态
    /// </summary>
    public enum InvitingRecordStatus
    {
        /// <summary>
        /// 邀请成功
        /// </summary>
        [Description("邀请成功")]
        InviteSuccess = 1,
        /// <summary>
        /// 邀请中
        /// </summary>
        [Description("邀请中")]
        Inviting = 0,
        /// <summary>
        /// 邀请失败
        /// </summary>
        [Description("邀请失败")]
        InviteFail = -1,
    }
}
