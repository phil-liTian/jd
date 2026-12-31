using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.WebAPP.API.HostCore.Util
{
    public static class XSSHelperExt
    {
        /// <summary>
        /// 反射处理Xss，不支持嵌套成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        public static void XSSFilter<T>(T t)
        {
            if (t == null)
            {
                return;
            }

            Type stringType = typeof(string);
            string newString = null;
            Type type = typeof(T);
            var fs = type.GetFields().Where(f => f.FieldType == stringType).ToArray();
            var ps = type.GetProperties().Where(p => p.PropertyType == stringType).ToArray();

            foreach (var f in fs)
            {
                newString = Mc.Web.Util.XSSHelper.XSSFilter(f.GetValue(t) as string);
                f.SetValue(t, newString);
            }

            foreach (var p in ps)
            {
                newString = Mc.Web.Util.XSSHelper.XSSFilter(p.GetValue(t) as string);
                p.SetValue(t, newString);
            }
        }

        /// <summary>
        /// 反射处理Xss，列表，不支持嵌套成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        public static void XSSFilter<T>(List<T> list)
        {
            if (list == null || list.Count == 0)
            {
                return;
            }

            Type stringType = typeof(string);
            string newString = null;
            Type type = typeof(T);
            var fs = type.GetFields().Where(f => f.FieldType == stringType).ToArray();
            var ps = type.GetProperties().Where(p => p.PropertyType == stringType).ToArray(); ;

            if (fs.Count() > 0 || ps.Count() > 0)
            {
                foreach (var t in list)
                {
                    foreach (var f in fs)
                    {
                        newString = Mc.Web.Util.XSSHelper.XSSFilter(f.GetValue(t) as string);
                        f.SetValue(t, newString);
                    }

                    foreach (var p in ps)
                    {
                        newString = Mc.Web.Util.XSSHelper.XSSFilter(p.GetValue(t) as string);
                        p.SetValue(t, newString);
                    }
                }
            }
        }
    }
}
