using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class VerifyCouponModel
    {
        public bool IsSuccess { get; set; }
    }

    public class VerifyCouponRequest : RequestModel,ISearchKey
    {
        public string cidStr { get; set; }

        /// <summary>
        /// Normal|正常， Used|已使用
        /// </summary>
        public string desStatus { get; set; }

        public string GetSearchKey()
        {
            return $"{cidStr}";
        }
    }

    [DataContract]
    public class VerifyCouponResponse : ResponseModel<VerifyCouponModel>
    {
        [DataMember(Name = "_e")]
        public string Message1 { get; set; }
    }
}
