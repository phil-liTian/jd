using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 券支持能力
    /// </summary>
    [Description("券支持能力")]
    public enum SupportAbility : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 发券支持全部成功 | 1
        /// </summary>
        [Description("发券支持全部成功")]
        SendAllSuccess = 1,

        /// <summary>
        /// 支持调用接口核销 | 2
        /// </summary>
        [Description("支持调用接口核销")]
        UseInterface = 2,

        /// <summary>
        /// 支持核销前检查 | 3
        /// </summary>
        [Description("支持核销前检查")]
        UseCheck = 3,

        /// <summary>
        /// 核销支持批量 | 4
        /// </summary>
        [Description("核销支持批量")]
        UseBatch = 4,

        /// <summary>
        /// 核销支持全部成功 | 5
        /// </summary>
        [Description("核销支持全部成功")]
        UseAllSuccess = 5,

        /// <summary>
        /// 支持券合并 | 6
        /// </summary>
        [Description("支持券合并")]
        Merge = 6,

        /// <summary>
        /// 支持券冻结 | 7
        /// </summary>
        [Description("支持券冻结")]
        Freeze = 7,

        /// <summary>
        /// 券冻结时支持全部成功 | 8
        /// </summary>
        [Description("券冻结时支持全部成功")]
        FreezeAllSuccess = 8,

        /// <summary>
        /// 支持券解冻 | 9
        /// </summary>
        [Description("支持券解冻")]
        Thaw = 9,

        /// <summary>
        /// 券解冻时支持全部成功 | 10
        /// </summary>
        [Description("券解冻时支持全部成功")]
        ThawAllSuccess = 10,

        /// <summary>
        /// 支持撤销核销 | 11
        /// </summary>
        [Description("支持撤销核销")]
        RevocationUse = 11,

        /// <summary>
        /// 支持查询此时此刻肯定可用券列表 | 12
        /// </summary>
        [Description("支持查询此时此刻肯定可用券列表")]
        QueryUsableCoupon = 12,

        /// <summary>
        /// 支持用户手动再领取一次 | 13
        /// </summary>
        [Description("支持用户手动再领取一次")]
        Receive = 13,

        /// <summary>
        /// 券作废 | 14
        /// </summary>
        [Description("券作废")]
        ReceiveCancel = 14,

        /// <summary>
        /// 券作废支持全部成功 | 15
        /// </summary>
        [Description("券作废支持全部成功")]
        ReceiveCancelAllSuccess = 15,
    }
}
