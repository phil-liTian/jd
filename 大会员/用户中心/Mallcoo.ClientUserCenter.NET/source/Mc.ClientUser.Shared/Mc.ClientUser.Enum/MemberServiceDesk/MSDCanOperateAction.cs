using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 客服台可操作
    /// </summary>
    public enum MSDCanOperateAction
    {
        /// <summary>
        /// 注销用户
        /// </summary>
        [Description("注销用户")]
        LogOffUser = 1,
        /// <summary>
        /// 冻结/解冻用户
        /// </summary>
        [Description("冻结/解冻用户")]
        FreezeThawUser = 2,
        /// <summary>
        /// 修改用户手机号
        /// </summary>
        [Description("修改用户手机号")]
        ChangeMobile = 3,
        /// <summary>
        /// 编辑用户资料
        /// </summary>
        [Description("编辑用户资料")]
        UpdateUserInfo = 4,
        /// <summary>
        /// 新增会员
        /// </summary>
        [Description("新增会员")]
        NewUser = 5,
        /// <summary>
        /// 注销会员
        /// </summary>
        [Description("注销会员")]
        LogOffMember = 6,
        /// <summary>
        /// 冻结/解冻会员
        /// </summary>
        [Description("冻结/解冻会员")]
        FreezeThawMember = 7,
        /// <summary>
        /// 会员等级调整
        /// </summary>
        [Description("会员等级调整")]
        GradeChange = 8,
        /// <summary>
        /// 调整积分
        /// </summary>
        [Description("调整积分")]
        ModifyBonus = 9,
    }
}
