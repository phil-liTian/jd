using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel
{
    [DataContract]
    public class BasePageRequest:BaseRequest
    {
        [DataMember(Name = "pageSize")]
        public int PageSize { get; set; }

        [DataMember(Name = "pageIndex")]
        public int PageIndex { get; set; }
    }
}
