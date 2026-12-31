using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace YiJia.Tenant.Enum
{
    public enum OrderType
    {
        [Description("线上订单")]
        OnlineOrder = 1,
        [Description("线下订单")]
        OfflineOrder = 2,
    }

    public enum ExportStatus
    {
        [Description("导出中")]
        Exporting = 0,
        [Description("导出成功")]
        ExportSuccess = 1,
        [Description("导出失败")]
        ExportFail = -1,
    }
}
