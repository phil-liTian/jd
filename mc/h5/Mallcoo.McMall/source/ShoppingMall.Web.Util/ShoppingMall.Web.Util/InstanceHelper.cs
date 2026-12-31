using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public static class InstanceHelper
    {
        public static List<T> GetInstances<T>()where T:class
        {
            var bt = typeof(T);
            var types = bt.Assembly.GetTypes().Where(type=> type.BaseType != null && type.BaseType.Name.Equals(bt.Name) && type.IsClass).ToList();
            List<T> cl = new List<T>();
            foreach (var type in types)
            {
                //找到接口
                var call = Activator.CreateInstance(type);
                cl.Add(call as T);
            }
            return cl;
        }
    }
}
