using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 批量上传异步任务TaskLog操作类型
    /// </summary>
    public enum BatchUploadHandleType
    {
        /// <summary>
        /// 不存在
        /// </summary>
        [Description("不存在")]
        NotExis = 0,
        /// <summary>
        /// 开始处理
        /// </summary>
        [Description("开始处理")]
        Processing = 1,
        /// <summary>
        /// 处理完成
        /// </summary>
        [Description("处理完成")]
        Success = 2,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("处理失败")]
        Fail = 3,
        /// <summary>
        /// 创建任务
        /// </summary>
        [Description("创建任务")]
        CreateEventTask=4,
        /// <summary>
        /// 取消任务
        /// </summary>
        [Description("取消任务")]
        Cancel =5,
        /// <summary>
        /// 执行
        /// </summary>
        [Description("执行")]
        Execute=6
    }
}
