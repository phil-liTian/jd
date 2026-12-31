using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团活动列表
    /// </summary>
    public class GroupActivityListResponse
    {
        /// <summary>
        /// 拼团活动列表集合
        /// </summary>
        public List<GroupActivitySModel> GAList { get; set; }
    }
}
