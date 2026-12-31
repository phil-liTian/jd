using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团活动Model
    /// </summary>
    public class GroupActivitySModel
    {
        /// <summary>
        /// 拼团活动ID
        /// </summary>
        public long GAID { get; set;  }

        /// <summary>
        /// 拼团活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 拼团类型
        /// </summary>
        public GAType GAType { get; set; }

        /// <summary>
        /// 拼团内容总数量
        /// </summary>
        public int ItemTotalCounts { get; set; }

        /// <summary>
        /// 拼团活动开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 拼团活动结束时间
        /// </summary>
        public DateTime ETime { get; set; }

        /// <summary>
        /// 拼团活动内容列表
        /// </summary>
        public List<GroupItemSModel> GroupItems { get; set; }
    }
}
