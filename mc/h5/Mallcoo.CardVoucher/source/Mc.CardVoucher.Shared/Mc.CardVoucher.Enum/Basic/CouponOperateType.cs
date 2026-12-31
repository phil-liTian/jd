using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券操作类型
    /// </summary>
    [Description("券操作类型")]
    public struct CouponOperateType
    {
        /// <summary>
        /// 初始
        /// </summary>
        public const string Init = "初始";

        /// <summary>
        /// 合并
        /// </summary>
        public const string Merge = "合并";

        /// <summary>
        /// 转赠
        /// </summary>
        public const string Donation = "转赠";
    }
}
