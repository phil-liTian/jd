using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.YouFang
{
    /// <summary>
    /// 规则层级类型
    /// </summary>
    public enum ConfigureTypeEnum
    {
        /// <summary>
        /// 商场层
        /// </summary>
        [Description("商场层")]
        Mall = 0,
        /// <summary>
        /// 业态层
        /// </summary>
        [Description("业态层")]
        Commercial = 1,
        /// <summary>
        /// 商户层
        /// </summary>
        [Description("商户层")]
        Merchant = 2,
    }
}
