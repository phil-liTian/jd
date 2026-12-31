using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分销用户类型
    /// </summary>
    public enum DrpUserType
    {
        /// <summary>
        /// 普通注册用户
        /// </summary>
        [Description("普通注册用户")]
        General = 1,

        /// <summary>
        /// 分销员用户
        /// </summary>
        [Description("分享官")]
        Distributor = 2,

        /// <summary>
        /// 经销商
        /// </summary>
        [Description("经销商")]
        Agency =3,

        /// <summary>
        /// 厂商用户
        /// </summary>
        [Description("厂商")]
        Manufacturer = 4,

        /// <summary>
        /// 平台
        /// </summary>
        [Description("平台")]
        Platform =5,

        /// <summary>
        /// 服务商
        /// </summary>
        [Description("服务商")]
        Provider = 6,

        /// <summary>
        /// 员工
        /// </summary>
        [Description("员工")]
        Staff = 7,

    }
}
