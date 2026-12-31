using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Distribution
{
    /// <summary>
    /// 分销活动列表
    /// </summary>
    public class DisActivityListResponse
    {
        /// <summary>
        /// 分销活动列表集合
        /// </summary>
        public List<DisActivitySModel> DAList { get; set; }
    }
}
