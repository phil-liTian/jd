using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
			using Jd.Api.Domain;
			namespace Jd.Api.Response
{

public class MarketServiceListGetResponse:JdResponse{
      [JsonProperty("services_result")]
public 				ServicesResult

                                                                                     servicesResult
 { get; set; }
	}
}
