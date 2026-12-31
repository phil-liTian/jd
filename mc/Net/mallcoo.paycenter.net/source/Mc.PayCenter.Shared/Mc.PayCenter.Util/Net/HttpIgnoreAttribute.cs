using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.Net
{
    /// <summary>
    /// 标记这种属性在网络请求中不进行传输
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, Inherited = true)]
    public class HttpIgnoreAttribute : Attribute
    {
    }
}
