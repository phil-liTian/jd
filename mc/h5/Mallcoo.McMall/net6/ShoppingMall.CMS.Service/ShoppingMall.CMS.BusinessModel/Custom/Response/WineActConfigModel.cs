using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 酒局配置Model
    /// </summary>
    public class WineActConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 活动轮次标识
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间（站点对DateTime的格式支持有问题，所以此处换成string）
        /// </summary>
        public string ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间（站点对DateTime的格式支持有问题，所以此处换成string）
        /// </summary>
        public string ActEndTime { get; set; }
    }
}
