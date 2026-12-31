using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 券操作方
    /// </summary>
    public enum OperationMethod : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        ///// <summary>
        ///// 不用核销|1
        ///// </summary>
        //[Description("不用核销")]
        //NotVerification = 1,

        /// <summary>
        /// 商场|2
        /// </summary>
        [Description("商场")]
        Mall = 2,

        /// <summary>
        /// 商户|3
        /// </summary>
        [Description("商户")]
        Shop = 3,
    }
}
