using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum.Basic
{
    /// <summary>
    /// 统计类别
    /// </summary>
    [Description("统计类别")]
    public enum StatisticsType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 商场 | 1
        /// </summary>
        [Description("项目")]
        Mall = 1,

        /// <summary>
        /// 商户 | 2
        /// </summary>
        [Description("商户")]
        Shop = 2,

        /// <summary>
        /// 总和 | 3
        /// </summary>
        [Description("总和")]
        MallShopSum = 3,
    }
}
