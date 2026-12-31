using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Job
{
    /// <summary>
    /// 对象工厂
    /// </summary>
    public static class ObjectFactory
    {
        /// <summary>
        /// 指定一个接口，获取所有实现该接口的类的实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static List<T> GetInsByInterface<T>()
            where T : class
        {
            var to = typeof(T);
            var assembly = to.Assembly;
            List<T> cl = new List<T>();
            //取出所有类型集合
            var types = assembly.GetTypes();
            //遍历所有类型，找到指定接口所有的实现类
            foreach (var type in types)
            {
                //找到接口
                if (type.GetInterface(to.Name) != null && !type.IsAbstract)
                {
                    var call = Activator.CreateInstance(type);
                    cl.Add(call as T);
                }
            }
            return cl;
        }
    }
}
