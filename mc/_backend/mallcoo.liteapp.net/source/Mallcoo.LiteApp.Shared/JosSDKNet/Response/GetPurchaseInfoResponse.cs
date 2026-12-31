using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
			using Jd.Api.Domain;
			namespace Jd.Api.Response
{

public class GetPurchaseInfoResponse:JdResponse{
      [JsonProperty("returnType")]
public 				JmServiceResult

             returnType
 { get; set; }
	}
}
