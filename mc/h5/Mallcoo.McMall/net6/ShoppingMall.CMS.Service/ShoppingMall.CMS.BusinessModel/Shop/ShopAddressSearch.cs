using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商户地址查询
    /// </summary>
    public class ShopAddressSearch
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public string Contact { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public ShopAddressSearch()
        {
            this.PageSize = 10;
        }
    }
}
