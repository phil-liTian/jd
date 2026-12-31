using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace YiJia.Tenant.Enum
{
    public enum ContrastType
    {
        [Description("无对比")]
        nocontrast =  0,
        [Description("对比")]
        contrast =1,
        [Description("同比")]
        last =2,
        [Description("环比")]
        circle =3,
        [Description("同环比")]
        lastAndCircle = 4
    }
}
