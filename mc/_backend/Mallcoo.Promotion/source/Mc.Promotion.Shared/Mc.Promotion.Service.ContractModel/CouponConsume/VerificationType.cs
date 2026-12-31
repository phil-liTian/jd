using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.ContractModel
{
    /// <summary>
    /// 核销类型
    /// </summary>
    [Description("核销类型")]
    public enum VerificationType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 不用核销|1
        /// </summary>
        [Description("不用核销")]
        NotVerification = 1,

        /// <summary>
        /// 商场核销|2
        /// </summary>
        [Description("商场核销")]
        MallVerification = 2,

        /// <summary>
        /// 商家核销|3
        /// </summary>
        [Description("商家核销")]
        ShopVerification = 3,
    }
}
