using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum DomainState
    {
        [Description("正常")]
        Normal = 1,
        [Description("更新中")]
        Updating = 2
    }
}
