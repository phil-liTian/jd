using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 附件上传状态
    /// </summary>
    public enum ApplyAttachUploadState
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 待上传
        /// </summary>
        [Description("待上传")]
        WaitUpload = 1,
        /// <summary>
        /// 上传成功
        /// </summary>
        [Description("上传成功")]
        Success = 2
    }
}
