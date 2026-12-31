using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    public class GetWineInfoRequest:RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 指定商品定制活动ID，选填
        /// 获取酒体时，如果为空时，会默认去取商场下第一个活动
        /// 获取风味、酒标、寄语时必传
        /// </summary>
        public long? CustomActivityId { get; set; }

        /// <summary>
        /// 分销码 
        /// </summary>
        public string DistributCode { get; set; }

        /// <summary>
        /// 选择酒体ID
        /// </summary>
        public string WineBodyID { get; set; }

    }
}
