using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Util
{
    /// <summary>
    /// 集合扩展方法
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// 集合分页
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="chunkSize">每页条数</param>
        /// <returns></returns>
        public static IEnumerable<List<T>> ChunkBy<T>(this List<T> source, int chunkSize)
        {
            for (int i = 0; i < source.Count; i += chunkSize)
            {
                yield return source.Skip(i).Take(chunkSize).ToList();
            }
        }
    }
}
