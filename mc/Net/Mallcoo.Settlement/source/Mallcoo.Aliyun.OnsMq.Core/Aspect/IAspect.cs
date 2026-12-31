using System;
using System.Collections.Generic;

namespace Mallcoo.Aliyun.OnsMq.Core.Aspect
{
    public interface IAspect
    {
        void Before(Dictionary<string, object> context);

        void After(Dictionary<string, object> context);

        void Exception(Exception e);
    }
}