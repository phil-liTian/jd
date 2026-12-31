using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    public enum TaskState
    {
        [Description("未知")]
        None = 0,
        [Description("导出中")]
        Watting = 1,
        [Description("导出成功")]
        Success = 2,
        [Description("导出失败")]
        OutOfRetry = 3,
    }
}
