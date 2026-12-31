using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取商品列表接口入参
    /// </summary>
    public class GetCustomProductListRequest : RequestModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long MallID { get; set; }
    }
}
