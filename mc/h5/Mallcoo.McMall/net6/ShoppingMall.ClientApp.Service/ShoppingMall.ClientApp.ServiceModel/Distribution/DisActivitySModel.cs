using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Distribution
{
    /// <summary>
    /// 分销活动Model - Client
    /// </summary>
    public class DisActivitySModel
    {
        /// <summary>
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set;  }

        /// <summary>
        /// 分销活动名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 分销内容总数量
        /// </summary>
        public long ItemsCount { get; set; }

        /// <summary>
        /// 分销活动开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 分销活动结束时间
        /// </summary>
        public DateTime ETime { get; set; }

        /// <summary>
        /// 分销活动内容列表
        /// </summary>
        public List<DisItemSModel> DisItems { get; set; }
    }
}
