using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.EC
{
    /// <summary>
    /// 电商收货地址变更
    /// </summary>
    public class ECommerceAddressChangeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 处理逻辑key
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 消息体
        /// </summary>
        public ECommerceAddressChangeModel Data { get; set; }
        /// <summary>
        /// SearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"";
        }
    }
}
