using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.DYC
{
    public enum Access
    {
        /// <summary>
        /// 主动领取
        /// </summary>
        [Description("主动")]
        Active =1,
        /// <summary>
        /// 自动发放
        /// </summary>
        [Description("被动")]
        Passive =2
    }
    public enum TaskType
    {
        /// <summary>
        /// 进度条
        /// </summary>
        [Description("进度条")]
        ProgressBar =1,
        /// <summary>
        /// 非进度条
        /// </summary>
        [Description("非进度条")]
        NotProgressBar =2
    }
}
