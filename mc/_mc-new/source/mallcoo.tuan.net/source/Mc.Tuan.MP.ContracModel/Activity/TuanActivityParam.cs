using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.MP.ContracModel
{
    /// <summary>
    /// 
    /// </summary>
    public class TuanActivityParam: TuanPager
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 营销活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品限购类型(按商品种类和按购买机会)
        /// </summary>
        public int GoodsLimitType { get; set; }

        /// <summary>
        /// 团购活动分类
        /// </summary>
        public int Type { get; set; }

        public TuanActivityParam()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
