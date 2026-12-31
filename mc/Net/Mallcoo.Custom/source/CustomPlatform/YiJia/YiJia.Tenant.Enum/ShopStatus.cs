using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace YiJia.Tenant.Enum
{
    public enum ShopStatus
    {
        [Description("正常")]
        Normal = 1,

        [Description("冻结")]
        Freez = 0,

        [Description("删除")]
        Delete = -1,
    }
}
