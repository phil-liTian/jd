using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 批量上传异步任务Task处理状态
    /// </summary>
    public enum BatchUploadProcessState
    {
        /// <summary>
        /// 不存在
        /// </summary>
        [Description("不存在")]
        NotExis = 0,
        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        Processing = 1,
        /// <summary>
        /// 完成
        /// </summary>
        [Description("处理完成")]
        Success = 2,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("处理失败")]
        Fail = 3,
        /// <summary>
        /// 未开始
        /// </summary>
        [Description("未开始")]
        NotProcess=4,
        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancel =5,
        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        LineUp = 6,

    }
}
