using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business
{
    /// <summary>
    /// 此属性标记此方法只是作为刷数据的，内部功能其实是不能被实际上面的功能使用到
    /// 未来IOC完善之后，此属性将被优先判断，并不参与实际执行
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class ProcessDataAttribute : Attribute
    {
    }
}
