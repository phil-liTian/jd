using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制获取sku
    /// </summary>
    public class GetSkuListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 指定商品定制活动ID，选填
        /// </summary>
        public long? CustomActivityId { get; set; }

        /// <summary>
        /// 仅返回有效的Sku, 比如库存为0的过滤掉
        /// </summary>
        public bool? OnlyShowValid { get; set; }

    }
}
