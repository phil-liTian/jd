using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取用户当前最早寄存时间 接口入参
    /// </summary>
    public class GetHomePageConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
    }
}
