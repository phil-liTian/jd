using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    /// <summary>
    /// 获取风味
    /// </summary>
    public class GetRelishResponse
    {
        /// <summary>
        ///CustomActivity ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 定制预计总耗时
        /// </summary>
        public int EstimateTime { get; set; }

        /// <summary>
        /// 风味头图
        /// </summary>
        public string RelishImg { get; set; }

        /// <summary>
        /// 酒体信息集合
        /// </summary>
        public List<RelishSModel> RelishList { get; set; }
    }

    
}
