using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum ReleaseType
    {
        [Description("")]
        None = 0,
        [Description("正式")]
        Product = 1,
        [Description("测试")]
        Test = 2
    }
}
