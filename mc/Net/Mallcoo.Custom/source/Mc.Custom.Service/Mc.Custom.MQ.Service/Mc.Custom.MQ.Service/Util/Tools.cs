using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Util
{
    public class Tools
    {
        /// <summary>
        /// 获取增加和移除的项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="oldList"></param>
        /// <param name="newList"></param>
        /// <param name="equalityComparer">比较器 ,默认则在值类型和String上使用类型自己的比较器，其他类型使用Json转换比较</param>
        /// <returns>增加,移除</returns>
        public static Tuple<IEnumerable<T>, IEnumerable<T>> GetAddAndRemoveItems<T>(IEnumerable<T> oldList, IEnumerable<T> newList, IEqualityComparer<T> equalityComparer = null)
        {
            var type = typeof(T);
            var add = new List<T>();
            var remove = new List<T>();
            foreach (var old in oldList)
            {
                if (!newList.Contains(old))
                {
                    remove.Add(old);
                }
            }
            foreach (var n in newList)
            {
                if (!oldList.Contains(n))
                {
                    add.Add(n);
                }
            }

            return new Tuple<IEnumerable<T>, IEnumerable<T>>(add, remove);
        }
    }

    /// <summary>
    /// 基于Json转换的比较
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class EqualityComparerByJson<T> : EqualityComparer<T>
    {
        public override bool Equals(T x, T y)
        {
            var itemX = JsonConvert.SerializeObject(x);
            var itemY = JsonConvert.SerializeObject(y);
            return itemX == itemY;
        }

        public override int GetHashCode(T obj)
        {
            var item = JsonConvert.SerializeObject(obj);
            return item.GetHashCode();
        }
    }

    public static class Extend
    {
        public static string getErrorMsg(this Exception ex)
        {
            var msg = ex.Message;
            if (ex.InnerException != null)
            {
                msg += "\n------------------------------------内部异常------------------------------------\n";
                msg += ex.InnerException.getErrorMsg();
            }
            return msg;
        }
    }
}
