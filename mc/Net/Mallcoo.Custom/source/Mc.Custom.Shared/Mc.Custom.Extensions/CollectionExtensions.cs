using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Extensions
{
    public static class CollectionExtensions
    {
        #region Dictionary
        public static Dictionary<TKey, TValue> ForEach<TKey, TValue>(this Dictionary<TKey, TValue> dic, Action<KeyValuePair<TKey, TValue>> action)
        {
            foreach (var item in dic)
            {
                action(item);
            }
            return dic;
        }
        public static Dictionary<TKey, TValue>.ValueCollection ForEach<TKey, TValue>(this Dictionary<TKey, TValue>.ValueCollection values, Action<TValue> action)
        {
            foreach (var item in values)
            {
                action(item);
            }
            return values;
        }
        #endregion
    }
}
