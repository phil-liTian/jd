using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 商品参与活动类型
    /// </summary>
    public enum GoodsJoinActivityType
    {
        /// <summary>
        /// 全部商品参加
        /// </summary>
        [Description("全部商品参加")]
        AllJoined = 1,
        /// <summary>
        /// 指定商品参加
        /// </summary>
        [Description("指定商品参加")]
        SpecifyJoined = 2,
    }
}
