using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存酒局配置接口 入参
    /// </summary>
    public class SaveWineActConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 总库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 活动轮次标识
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime ActStartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime ActEndTime { get; set; }
    }
}
