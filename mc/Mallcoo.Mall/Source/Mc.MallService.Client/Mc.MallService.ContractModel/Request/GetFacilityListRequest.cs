using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    [DataContract]
    public class GetFacilityListRequest : BaseRequest
    {
        [DataMember(Name ="mallId")]
        public long MallID { get; set; }
    }
}
