using System;

namespace Mc.PayCenter.Util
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
