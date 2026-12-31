using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 查询
    /// </summary>
    public class MallcooBrandSearch
    {
        /// <summary>
        /// 关键字匹配
        /// </summary>
        public string Key { get; set; }


        /// <summary>
        /// 默认取几条
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MallcooBrandSearch()
        {
            this.PageSize = 10;
        }
    }
}
