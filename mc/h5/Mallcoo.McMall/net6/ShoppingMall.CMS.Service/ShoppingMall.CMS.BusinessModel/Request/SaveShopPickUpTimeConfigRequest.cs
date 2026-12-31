using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 保存商户自提配置
    /// </summary>
    public class SaveShopPickUpTimeConfigRequest
    {
        /// <summary>
        /// 集团Id
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 每日最早可提货时间
        /// </summary>
        public TimeSpan? EarliestTime { get; set; }

        /// <summary>
        /// 每日最晚可提货时间
        /// </summary>
        public TimeSpan? LatestTime { get; set; }

        /// <summary>
        /// 预约提货最长时段。自然日 0 表示当天，若当天没有时段，则展示第二天的预约时间
        /// </summary>
        public int LongestPeriod { get; set; }

        /// <summary>
        /// 提货时段最小间隔 单位 分钟，若不满足则不展示最后一个时段
        /// </summary>
        public int ShortestInterval { get; set; }
    }
}
