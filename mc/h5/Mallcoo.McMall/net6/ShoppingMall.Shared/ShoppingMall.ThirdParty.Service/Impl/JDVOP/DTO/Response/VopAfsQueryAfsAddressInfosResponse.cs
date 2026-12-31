using Jd.Api.Domain;
using Jd.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    public class VopAfsQueryAfsAddressInfosResponse : JdResponse
    {
        [JsonProperty("openRpcResult")]
        public OpenRpcResult openRpcResult { get; set; }
    }
}
