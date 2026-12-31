using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum VersionType
    {
        [Description("")]
        None = 0,
        [Description("定制")]
        Custom = 1,
        [Description("标准")]
        Standard = 2
    }
}
