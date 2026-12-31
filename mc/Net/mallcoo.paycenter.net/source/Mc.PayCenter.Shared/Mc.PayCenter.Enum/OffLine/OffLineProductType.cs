using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public enum OffLineProductType:int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 口碑
        /// </summary>
        [Description("支付宝（口碑）")]
        AliKouBei = 1,

        /// <summary>
        /// 支付宝直联
        /// </summary>
        [Description("支付宝（直联）")]
        AliDirect = 2,
        /// <summary>
        /// 支付宝间联
        /// </summary>
        [Description("支付宝（间联）")]
        AliIndirect = 3,
        /// <summary>
        /// 微信商圈
        /// </summary>
        [Description("微信商圈")]
        WeiXinMall = 4,
        /// <summary>
        /// 云闪付商圈
        /// </summary>
        [Description("云闪付商圈")]
        YunShanFuMall = 5,
        /// <summary>
        /// 美团
        /// </summary>
        [Description("美团")]
        MeiTuanMall = 6,
        /// <summary>
        /// 美团点评
        /// </summary>
        [Description("点评")]
        MeiTuanDianPing = 7,
    }
}
