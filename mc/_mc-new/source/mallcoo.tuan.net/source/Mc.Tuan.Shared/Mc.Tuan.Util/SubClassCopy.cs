using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Util
{
    public static class SubClassCopy
    {
        /// <summary>
        /// Copy To SubClass
        /// </summary>
        /// <typeparam name="TSub"></typeparam>
        /// <typeparam name="TPar"></typeparam>
        /// <param name="parent"></param>
        /// <returns></returns>
        public static TSub ToSub<TSub,TPar>(this TPar parent) where TSub:TPar
        {
            TSub child = Activator.CreateInstance<TSub>();


            var parentType = typeof(TPar);


            var properties = parentType.GetProperties();


            foreach (var propertie in properties)
            {
                if (propertie.CanRead && propertie.CanWrite)
                {
                    propertie.SetValue(child, propertie.GetValue(parent, null), null);
                }
            }


            return child;
        }
    }
}
