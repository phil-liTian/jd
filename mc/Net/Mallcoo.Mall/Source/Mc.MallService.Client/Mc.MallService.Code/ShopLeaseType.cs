using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.Code
{
    /// <summary>
    /// 商户租赁方式
    /// </summary>
    public enum ShopLeaseType : int
    {
        /// <summary>
        /// 非必填（防止序列问题）
        /// </summary>
        [Description("请选择")]
        None = 0,

        /// <summary>
        /// 固定租金
        /// </summary>
        [Description("FixedRent")]
        FixedRent = 1,

        /// <summary>
        /// 抽成比例
        /// </summary>
        [Description("抽成比例")]
        Proportionate = 2,

        /// <summary>
        /// 固定+抽成
        /// </summary>
        [Description("固定+抽成")]
        Both = 3,
    }
}
