using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 通用码平台业务
    /// </summary>
    public enum CommonCodeBussiness
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// 买单
        /// </summary>
        [Description("买单")]
        PayBill = 1,

        /// <summary>
        /// 券码导出
        /// </summary>
        [Description("券码导出")]
        CouponCodeExport = 2,

        /// <summary>
        /// 企业微信
        /// </summary>
        [Description("企业微信")]
        QyWechat = 3,
        /// <summary>
        /// 车场
        /// </summary>
        [Description("车场")]
        Park =4,
    }
}
