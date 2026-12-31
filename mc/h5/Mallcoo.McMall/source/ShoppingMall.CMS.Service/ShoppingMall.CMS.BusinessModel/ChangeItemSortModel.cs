using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ChangeItemSortModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 原精选商品ID
        /// </summary>
        public long SourceID { get; set; }

        /// <summary>
        /// 目标精选商品ID
        /// </summary>
        public long TargetID { get; set; }
    }
}
