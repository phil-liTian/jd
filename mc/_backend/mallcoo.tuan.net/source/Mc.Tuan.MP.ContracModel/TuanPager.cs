using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.MP.ContracModel
{
    /// <summary>
    /// 团购支持分页
    /// </summary>
    public class TuanPager
    {
        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页码，从1开始
        /// </summary>
        public int PageIndex { get; set; }
    }

    /// <summary>
    /// 返回团购分页结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TuanPager<T> : TuanPager
    {
        /// <summary>
        /// 数据
        /// </summary>
        public List<T> Data { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }
    }
}
