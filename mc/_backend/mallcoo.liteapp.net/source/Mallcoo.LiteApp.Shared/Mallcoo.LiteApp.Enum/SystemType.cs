using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum SystemType
    {
        [Description("未知")]
        None = 0,
        [Description("团购")]
        Tuan = 13,
        [Description("电商")]
        Shopping = 14,
     
    }
}
