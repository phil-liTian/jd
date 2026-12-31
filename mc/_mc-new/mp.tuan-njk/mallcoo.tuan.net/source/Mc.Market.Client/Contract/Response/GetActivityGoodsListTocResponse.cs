using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract.Response
{
    /// <summary>
    /// 查询商品涉及的活动信息
    /// </summary>
    public class GetActivityGoodsListTocResponse
    {
        public List<GoodsDetail> goodsDetailList { get; set; }

        /// <summary>
        /// 活动详情信息
        /// </summary>
        public class GoodsDetail
        {
            public ActivityDetail activityDetail { get; set; }
            public List<ActivityInfo> activityInfos { get; set; }
            public bool currentActive { get; set; }
            public long goodsId { get; set; }

            public class ActivityDetail
            {
                public long ActivityGoodsId { get; set; }
                public long ActivityId { get; set; }
                public string EndTime { get; set; }
                public string StartTime { get; set; }
                public int? Stock { get; set; }
                public int? StockLimit { get; set; }
            }

            public class ActivityInfo
            {
                public string activityLabel { get; set; }
                public string activityName { get; set; }
                public string description { get; set; }
            }
        }
    }
}
