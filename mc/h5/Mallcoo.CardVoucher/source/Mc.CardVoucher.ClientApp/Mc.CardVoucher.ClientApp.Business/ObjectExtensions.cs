using System;
using System.Collections.Generic;

namespace Mc.CardVoucher.ClientApp.Business
{
    public static class ObjectExtensions
    {
        public static IEnumerable<TSource> ToDistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            HashSet<TKey> seenKeys = new HashSet<TKey>();
            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }
    }
}
