using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Enum
{
    /// <summary>
    /// 会员卡异步开卡状态
    /// </summary>
    public enum SyncState
    {
        /// <summary>
        /// 不存在提交的开卡请求
        /// </summary>
        NotExis = 0,
        /// <summary>
        /// 异步开卡中
        /// </summary>
        Processing = 1,
        /// <summary>
        /// 异步开卡成功
        /// </summary>
        Success = 2,
        /// <summary>
        /// 异步开卡失败
        /// </summary>
        Fail = 3
    }
}
