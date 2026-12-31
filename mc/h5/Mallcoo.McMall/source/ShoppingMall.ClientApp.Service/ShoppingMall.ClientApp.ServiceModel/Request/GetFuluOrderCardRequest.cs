using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取福禄卡密信息
    /// </summary>
    public class GetFuluOrderCardRequest : RequestModel
    {
        public long MallID { get; set; }

        public long OrderID { get; set; }
    }
}
