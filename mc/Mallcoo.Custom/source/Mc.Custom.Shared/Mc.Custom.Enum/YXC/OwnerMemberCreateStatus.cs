using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.YXC
{
    /// <summary>
    /// 会员创建状态
    /// </summary>
    public enum OwnerMemberCreateStatus
    {
        /// <summary>
        /// 待创建
        /// </summary>
        [Description("待创建")]
        Pending,
        /// <summary>
        ///创建中
        /// </summary>
        [Description("创建中")]
        Creating,
        /// <summary>
        /// 创建成功
        /// </summary>
        [Description("成功")]
        Success,
        /// <summary>
        /// 创建失败
        /// </summary>
        [Description("失败")]
        Fail,
    }
    /// <summary>
    /// 标签状态
    /// </summary>
    public enum OwnerMemberTagStatus 
    {
        /// <summary>
        /// --
        /// </summary>
        [Description("--")]
        None,
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail,
        /// <summary>
        /// 删除
        /// </summary>
        [Description("删除")]
        Delete,


    }
}
