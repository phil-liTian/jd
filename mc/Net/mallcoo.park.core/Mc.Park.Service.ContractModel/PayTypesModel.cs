
using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 支付方式
    /// </summary>
    public class PayTypeModel
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType pt { get; set; }
    }

    public class GetPayTypesRequest : RequestModel, ISearchKey
    {
        public long mid { get; set; }

        public long sid { get; set; }

        public string pt { get; set; }

        public int isweb { get; set; }

        public int _s { get; set; }

        public string GetSearchKey()
        {
            return $"{mid}";
        }
    }

    public class GetPayTypesResponse : ResponseModel<List<PayTypeModel>>
    {

    }
}
