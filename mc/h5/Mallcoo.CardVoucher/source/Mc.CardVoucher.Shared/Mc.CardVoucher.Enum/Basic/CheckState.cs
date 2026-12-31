using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 审核状态
    /// </summary>
    [Description("审核状态")]
    public enum CheckState : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 微信待审核
        /// </summary>
        [Description("微信待审核")]
        Pending = 1,

        /// <summary>
        /// 审核成功
        /// </summary>
        [Description("审核成功.")]
        Success = 2,

        /// <summary>
        /// 审核失败
        /// </summary>
        [Description("审核失败.")]
        Failure = 3,

        /// <summary>
        /// 待投放
        /// </summary>
        [Description("待投放.")]
        DaiTouFang = 4,

        /// <summary>
        /// 已投放
        /// </summary>
        [Description("已投放.")]
        YiTouFang = 5,

        /// <summary>
        /// 违规下架
        /// </summary>
        [Description("违规下架.")]
        WeiGuiXiaJia = 6,

        /// <summary>
        /// 审核中
        /// </summary>
        [Description("审核中.")]
        ShenHeZhong = 7,

        /// <summary>
        /// 微信新增失败
        /// </summary>
        [Description("微信新增失败.")]
        AddWXFailure = 8,

        /// <summary>
        /// 微信修改失败
        /// </summary>
        [Description("微信修改失败.")]
        UpdateWXFailure = 9,

        /// <summary>
        /// 微信库存同步失败
        /// </summary>
        [Description("微信库存同步失败.")]
        InventoryWXSyncFailure = 10,
    }
}
