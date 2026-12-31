using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取商品模板数据
    /// </summary>
    public class GetProductTplDataRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get;set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
    }
}
