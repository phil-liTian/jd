using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取商户自提预约时间配置
    /// </summary>
    public class GetShopPickUpTimeConfigModel
    {
        /// <summary>
        /// 每日最早可提货时间
        /// </summary>
        public string EarliestTime { get; set; }

        /// <summary>
        /// 每日最晚可提货时间
        /// </summary>
        public string LatestTime { get; set; }

        /// <summary>
        /// 预约提货最长时段 0 表示当天
        /// </summary>
        public int LongestPeriod { get; set; }

        /// <summary>
        /// 提货时段最小间隔 单位 分钟
        /// </summary>
        public int ShortestInterval { get; set; }
    }
}
