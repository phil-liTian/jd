using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.MQ
{
    public enum PublishStatus
    {
        /// <summary>
        /// 未发布 | 0
        /// </summary>
        [Description("未发布")]
        UnPublish = 0,

        /// <summary>
        /// 发布成功 | 1
        /// </summary>
        [Description("发布成功")]
        Published = 1,

        /// <summary>
        /// 发布失败 | -1
        /// </summary>
        [Description("发布失败")]
        Failed = -1

    }
}
