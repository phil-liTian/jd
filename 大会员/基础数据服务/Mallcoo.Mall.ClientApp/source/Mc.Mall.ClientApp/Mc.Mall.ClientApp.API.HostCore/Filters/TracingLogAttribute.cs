using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Raven.Rpc.Tracing;
using Mc.Mall.ClientApp.Service.ContractModel;

namespace Mc.Mall.ClientApp.API.HostCore.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = Util.WebConfig.SystemID;
            this.systemName = Util.WebConfig.SystemName;
            this.environment = Util.WebConfig.EnvironmentType.ToString();
        }
        
    }
}
