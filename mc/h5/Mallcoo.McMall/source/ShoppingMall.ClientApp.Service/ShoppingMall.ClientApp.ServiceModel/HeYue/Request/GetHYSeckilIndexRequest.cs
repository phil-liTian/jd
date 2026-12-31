using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.HeYue.Request
{
    /// <summary>
    /// 获取秒杀活动名称列表
    /// </summary>
    public class GetHYSeckilIndexRequest: RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID 当Classify==2 时有效
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 活动类型 1 商场 2 商户
        /// </summary>
        public SeckillClassify Classify { get; set; }
    }
}
