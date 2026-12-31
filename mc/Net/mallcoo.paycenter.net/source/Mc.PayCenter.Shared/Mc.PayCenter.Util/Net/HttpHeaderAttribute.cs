using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.Net
{
    /// <summary>
    /// 在网络请求中，此数据将会被放入请求头中
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, Inherited = true)]
    public class HttpHeaderAttribute : Attribute
    {

    }
}
