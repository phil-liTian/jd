using Jd.Api;
using Jd.Api.Domain;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class QueryAfterSaleAddressOpenResponse : JdResponse
    {
        [JsonProperty("openRpcResult")]
        public OpenRpcResult

       openRpcResult
        { get; set; }
    }
}
