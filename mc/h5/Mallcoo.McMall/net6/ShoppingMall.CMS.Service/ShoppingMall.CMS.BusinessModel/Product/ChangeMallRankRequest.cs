using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商品的商场排序修改 请求
    /// </summary>
    public class ChangeMallRankRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 排序值
        /// </summary>
        public int RankByMall { get; set; }
    }
}
