using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class OrderQueryParam : BaseParam, ISearchKey
    {
        /// <summary>
        /// 猫酷订单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        public string GetSearchKey()
        {
            return $"OrderQueryParam_{OrderTradeNo}";
        }
    }
}
