using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 账号类型
    /// </summary>
    public enum MerchantAccountType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 1,

        /// <summary>
        /// 商场
        /// </summary>
        [Description("商场")]
        Mall = 2,
        /// <summary>
        /// 猫酷平台
        /// </summary>
        [Description("猫酷平台")]
        MallcooPlatform = 3,
        /// <summary>
        /// 个人
        /// </summary>
        [Description("个人")]
        Personal = 4,
    }
}
