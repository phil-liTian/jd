using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.CDGHTD
{
    public enum VisitorReason
    {
        [Description("商务")]
        Business,
        [Description("面试")]
        JobInterview
    }
    public enum PersonType
    {
        [Description("租户")]
        Tenant,
        [Description("访客")]
        Visitor

    }

}
