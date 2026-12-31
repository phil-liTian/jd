using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账状态
    /// </summary>
    public enum SharingProfitStatus:int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 待分账
        /// </summary>
        [Description("待分账")]
        WaitShare = 1,

        /// <summary>
        /// 分账中
        /// </summary>
        [Description("分账中")]
        Sharing = 2,

        /// <summary>
        /// 分账成功
        /// </summary>
        [Description("分账成功")]
        Finished = 3,

        /// <summary>
        /// 分账失败
        /// </summary>
        [Description("分账失败")]
        Failed = 4,
        /// <summary>
        /// 待解冻
        /// </summary>
        [Description("待解冻")]
        WaitUnFreeze = 5,
        /// <summary>
        /// 分账失败，自动重试
        /// </summary>
        [Description("分账失败，自动重试")]
        AutoRetry = 6
    }
}
