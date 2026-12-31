using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    ///异步状态
    /// </summary>
    public enum SyncState
    {
        /// <summary>
        /// 不存在
        /// </summary>
        [Description("不存在")]
        NotExis =0,
        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        Processing =1,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success =2,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail =3
    }
}
