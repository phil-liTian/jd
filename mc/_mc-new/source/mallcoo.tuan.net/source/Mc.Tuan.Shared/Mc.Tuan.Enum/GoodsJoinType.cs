using System.ComponentModel;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 活动参与类型
    /// </summary>
    public enum GoodsJoinType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 指定商品参加
        /// </summary>
        [Description("指定商品参加")]
        SpecifyJoined = 1,

        /// <summary>
        /// 全部商品参加
        /// </summary>
        [Description("全部商品参加")]
        AllJoined = 2,

    }
}
