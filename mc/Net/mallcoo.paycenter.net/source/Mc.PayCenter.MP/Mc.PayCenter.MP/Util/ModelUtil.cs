using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Util
{
    /// <summary>
    /// 这个类不推荐使用
    /// </summary>
    public class ModelUtil
    {
        /// <summary>
        /// 此方法对内存的占用比较高，在mvc项目中使用也不合适
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T1"></typeparam>
        /// <param name="t1"></param>
        /// <returns></returns>
        public static T Convert<T1, T>(T1 t1)
        {
            if (t1 == null)
            {
                return default(T);
            }
            try
            {
                return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(t1));
            }
            catch (Exception)
            {
            }
            return default(T);
        }
    }
}