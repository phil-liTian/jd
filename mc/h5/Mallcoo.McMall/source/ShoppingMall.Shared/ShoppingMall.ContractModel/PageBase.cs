using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 分页
    /// </summary>
    public class PageBase<T>
    {

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 分页数据
        /// </summary>
        public List<T> Data { get; set; }
    }
}
