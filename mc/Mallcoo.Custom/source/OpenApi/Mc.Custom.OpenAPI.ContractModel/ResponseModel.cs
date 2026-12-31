using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.OpenAPI.ContractModel
{

    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseModel()
        {
            Code = 0;
        }

        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "msg")]
        public override string Message { get; set; }
    }
}
