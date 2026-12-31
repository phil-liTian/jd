using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.OpenAPI.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = Util.Config.SystemID;
            this.systemName = Util.Config.SystemName;
            this.environment = Util.Config.EnvironmentType;
        }

    }
}
