using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Exceptions
{
    /// <summary>
    /// 功能未正确配置
    /// </summary>
    public class NotConfiguredException : Exception
    {
        public override string Message => "功能未正确配置";
    }
}