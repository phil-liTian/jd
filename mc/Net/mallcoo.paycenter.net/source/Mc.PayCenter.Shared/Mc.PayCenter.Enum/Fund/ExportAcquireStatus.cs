using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    [Description("导出获取状态")]
    public enum ExportAcquireStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 获取中
        /// </summary>
        [Description("获取中")]
        AcquireIn = 2,

        /// <summary>
        /// 已发送
        /// </summary>
        [Description("已发送")]
        SendSuccess = 3,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 4,

        /// <summary>
        /// 发送失败
        /// </summary>
        [Description("发送失败")]
        SendFailed = 5,
    }
}
