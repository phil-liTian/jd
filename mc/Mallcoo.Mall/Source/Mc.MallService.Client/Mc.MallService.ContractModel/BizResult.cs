using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Mc.Mall.Service.ContractModel
{
    [DataContract]
    public class BizResult<TData>
    {
        [DataMember(Name = "bizCode")]
        public int BizCode { get; set; }

        [DataMember(Name = "data")]
        public TData Data { get; set; }

        [DataMember(Name = "msg")]
        public string Message { get; set; }
    }
}
