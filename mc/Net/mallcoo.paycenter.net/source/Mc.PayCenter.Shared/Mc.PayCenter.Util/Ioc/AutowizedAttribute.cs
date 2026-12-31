using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.Ioc
{
    /// <summary>
    /// spring ioc框架尝试
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class AutowizedAttribute : Attribute
    {

    }
}
