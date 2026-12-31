using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制获取配置
    /// </summary>
    public class GetBCConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
