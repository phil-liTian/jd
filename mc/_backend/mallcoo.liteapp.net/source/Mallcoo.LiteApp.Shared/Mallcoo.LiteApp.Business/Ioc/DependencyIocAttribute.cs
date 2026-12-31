using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.Ioc
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class DependencyIocAttribute : Attribute
    {
        public Type InterFaceType { get; set; }
        public object[] Keys { get; set; }

        public DependencyIocAttribute(Type type, params object[] keys)
        {
            InterFaceType = type;
            Keys = keys;
        }
    }
}
