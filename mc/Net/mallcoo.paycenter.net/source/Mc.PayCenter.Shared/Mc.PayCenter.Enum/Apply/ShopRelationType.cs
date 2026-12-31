using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 商户关联类型
    /// </summary>
    public enum ShopRelationType:int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 独立
        /// </summary>
        [Description("自主进件")]
        Independence = 1,

        /// <summary>
        /// 关联
        /// </summary>
        [Description("关联")]
        Relationed = 2,
    }
}
