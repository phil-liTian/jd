using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupons
{
    public enum NumType
    {
        /// <summary>
        /// 单选券
        /// </summary>
        [Description("单选券")]
        Single = 1,

        /// <summary>
        /// 多选券
        /// </summary>
        [Description("多选券")]
        Multiple = 2,

        /// <summary>
        /// 全选券
        /// </summary>
        [Description("全选券")]
        All = 3,

    }


    /// <summary>
    /// 礼包状态
    /// </summary>
    public enum PackageStatus
    {
        /// <summary>
        /// 已上线
        /// </summary>
        [Description("已上线")]
        OnLine = 1,

        /// <summary>
        /// 已下线
        /// </summary>
        [Description("已下线")]
        OffLine = 0,
    }


    /// <summary>
    /// 发券状态
    /// </summary>
    public enum SendCouponStatus
    {
        /// <summary>
        /// 未发放
        /// </summary>
        [Description("未发放")]
        Not = 0,

        /// <summary>
        /// 发放成功
        /// </summary>
        [Description("发放成功")]
        Success = 1,

        /// <summary>
        /// 部分发送失败
        /// </summary>
        [Description("部分发送失败")]
        PartialSuccess = 2,

        /// <summary>
        /// 发放失败
        /// </summary>
        [Description("发放失败")]
        Fail = -1,
    }

    public enum PackageRuleStatus
    {
        /// <summary>
        /// 可购买
        /// </summary>
        [Description("可购买")]
        Normal = 1,

        /// <summary>
        /// 已售罄
        /// </summary>
        [Description("已售罄")]
        SellOut = 2,

        /// <summary>
        /// 已下线
        /// </summary>
        [Description("已下线")]
        OffLine = 3,

        /// <summary>
        /// 暂未开始,敬请期待
        /// </summary>
        [Description("暂未开始,敬请期待")]
        Before = 4,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已结束")]
        Expired = 5,
    }

    public enum TakeStatus
    {
        /// <summary>
        /// 未领完
        /// </summary>
        [Description("未领完")]
        HaveMore = 1,

        /// <summary>
        /// 已领完
        /// </summary>
        [Description("已领完")]
        NotHave = 2,
    }
}
