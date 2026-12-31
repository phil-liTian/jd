using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 分销订单明细状态
    /// </summary>
    public enum DOrderDetailStatus
    {
        ///// <summary>
        ///// 待生成
        ///// </summary>
        //UnCreate=0,

        /// <summary>
        ///待发放
        /// </summary>
        [Description("待发放")]
        UnRelease = 1,

        ///// <summary>
        ///// 发放中
        ///// </summary>
        //[Description("发放中")]
        //Releaseing = 2,

        /// <summary>
        /// 已发放
        /// </summary>
        [Description("已发放")]
        Released =3,

        /// <summary>
        /// 发放失败
        /// </summary>
        [Description("发放失败")]
        ReleaseFail =4,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Canceled =5,

        /// <summary>
        /// 已提现
        /// </summary>
        [Description("已提现")]
        WithDrawed = 6
    }
}
