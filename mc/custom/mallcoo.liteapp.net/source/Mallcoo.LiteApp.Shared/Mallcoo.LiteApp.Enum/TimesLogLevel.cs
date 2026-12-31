using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum TimesLogLevel
    {
        [Description("Info")]
        Info = 2,
        [Description("Warn")]
        Warn = 4,
        [Description("Error")]
        Error = 8,
    }
}
