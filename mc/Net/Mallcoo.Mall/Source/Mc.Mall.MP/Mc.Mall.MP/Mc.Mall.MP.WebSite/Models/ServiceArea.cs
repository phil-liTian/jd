using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class GetAreaListRequest
    {
        public int? AreaType { get; set; }
        public int? AreaStatus { get; set; }
        public string AreaName { get; set; }
        public long? MallID { get; set; }
    }

    public class GetAreaListResponse
    {
        [JsonProperty("m")]
        public int M { get; set; }

        [JsonProperty("e")]
        public string E { get; set; }

        [JsonProperty("d")]
        public ResponseData D { get; set; }
    }

    public class ResponseData
    {
        [JsonProperty("bizCode")]
        public int BizCode { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("data")]
        public List<ServiceArea> Data { get; set; }
    }

    public class ServiceArea
    {
        public long Id { get; set; }
        public long MallId { get; set; }
        public string AreaNo { get; set; }
        public int AreaType { get; set; }
        public int? AreaStatus { get; set; }
        public string ServiceAreaCode { get; set; }
        public string ServiceAreaName { get; set; }
    }
}
