using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
			using Jd.Api.Domain;
			namespace Jd.Api.Response
{

public class MarketServiceGetResponse:JdResponse{
      [JsonProperty("service_result")]
public 				ServiceResult

                                                                                     serviceResult
 { get; set; }
	}
}
