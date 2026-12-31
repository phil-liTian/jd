using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = "Hui_Service";
            this.systemName = "优惠活动服务接口";
            this.environment = Core.WebConfig.EnvironmentType.ToString();
        }
    }
}
