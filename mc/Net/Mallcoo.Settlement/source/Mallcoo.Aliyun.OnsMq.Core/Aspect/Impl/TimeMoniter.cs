using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.Helper;
using NLog;

namespace Mallcoo.Aliyun.OnsMq.Core.Aspect.Impl
{
    public class TimeMoniter : IAspect
    {
        private ILog _logger;

        private readonly string proxyClassName;

        private TimeMoniter()
        {
        }

        public TimeMoniter(string proxyClassName)
        {
            this.proxyClassName = proxyClassName;
            _logger = ClientHelper.GetLoggerProxy(LogManager.GetLogger("Mallcoo.Aliyun.OnsMq.Core-" + proxyClassName));
        }

        public void Before(Dictionary<string, object> context)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            if (!context.Keys.Contains("TimeMoniter"))
            {
                context.Add("TimeMoniter", sw);
            }
        }

        public void After(Dictionary<string, object> context)
        {
            if (context.Keys.Contains("TimeMoniter"))
            {
                Stopwatch sw = (Stopwatch) context["TimeMoniter"];
                sw.Stop();
                long times = sw.ElapsedMilliseconds;
                _logger.Info($"耗时{times}ms");
            }
        }

        public void Exception(Exception e)
        {
            throw new NotImplementedException();
        }
    }
}