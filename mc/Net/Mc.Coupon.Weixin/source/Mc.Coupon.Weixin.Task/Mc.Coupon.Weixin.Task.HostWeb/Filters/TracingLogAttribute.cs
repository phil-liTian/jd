using Mc.Coupon.Weixin.Task.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.Task.HostWeb.Filters
{
    /// <summary>
    /// Tracing日志
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = WebConfig.SystemID;
            this.systemName = WebConfig.SystemName;
            this.environment = WebConfig.EnvironmentType.ToString();
        }
    }
}