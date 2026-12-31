using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service.Util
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
            if (equalityComparer == null)
            {
                if (type.IsValueType || typeof(String) == type)
                {
                    var _except = oldList.Union(newList);
                    var _add = _except.Except(oldList).ToArray();
                    var _remove = _except.Except(newList).ToArray();
                    return new Tuple<IEnumerable<T>, IEnumerable<T>>(_add, _remove);
                }
                else
                {
                    equalityComparer = new EqualityComparerByJson<T>();
                }
            }
            var except = oldList.Union(newList, equalityComparer);
            var add = except.Except(oldList, equalityComparer).ToArray();
            var remove = except.Except(newList, equalityComparer).ToArray();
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
}
