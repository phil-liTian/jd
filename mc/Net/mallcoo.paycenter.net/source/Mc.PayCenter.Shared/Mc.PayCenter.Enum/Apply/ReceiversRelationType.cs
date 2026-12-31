using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.Apply
{

    /// <summary>
    /// 与分账方的关系类型
    /// </summary>
    public enum ReceiversRelationType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 供应商
        /// </summary>
        [Description("供应商")]
        SUPPLIER = 1,
        /// <summary>
        /// 分销商
        /// </summary>
        [Description("分销商")]
        DISTRIBUTOR = 2,
        /// <summary>
        /// 服务商
        /// </summary>
        [Description("服务商")]
        SERVICE_PROVIDER = 3,
        /// <summary>
        /// 平台
        /// </summary>
        [Description("平台")]
        PLATFORM = 4,
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        OTHERS = 5,

    }
}
