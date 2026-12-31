using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 发券结果
    /// </summary>
    public enum CatSendStatus:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success =1,

        /// <summary>
        /// 待领取
        /// </summary>
        [Description("待领取")]
        UnClaimed =2,

        /// <summary>
        /// 放弃发券
        /// </summary>
        [Description("放弃发券")]
        GiveUpBond =3,

        /// <summary>
        /// 重复领取
        /// </summary>
        [Description("重复领取")]
        RepeatReceive =4,

        /// <summary>
        /// 库存不足
        /// </summary>
        [Description("库存不足")]
        StockNotEnough = 5,

        /// <summary>
        /// 重复领取
        /// </summary>
        [Description("网络错误")]
        NetWorkErr = 6,

    }
}
