using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购机会业务类型
    /// </summary>
    public enum BuyChanceBusinessType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        ///IMS
        /// </summary>
        [Description("IMS")]
        IMS = 1,
        /// <summary>
        /// 京东白得
        /// </summary>
        [Description("京东白得")]
        JDFree =2,
        /// <summary>
        /// 勋章
        /// </summary>
        [Description("勋章")]
        Medal = 3,
        /// <summary>
        /// 开放平台
        /// </summary>
        [Description("开放平台")]
        OpenPlatform =4,
        /// <summary>
        /// 邀请有礼
        /// </summary>
        [Description("邀请有礼")]
        Invite = 5,
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 50,
    }
}
