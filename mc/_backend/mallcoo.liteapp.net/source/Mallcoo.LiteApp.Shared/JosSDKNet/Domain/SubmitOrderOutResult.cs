using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class SubmitOrderOutResult:JdObject{
      [JsonProperty("requestId")]
public 				string

             requestId
 { get; set; }
      [JsonProperty("settlementUrl")]
public 				string

             settlementUrl
 { get; set; }
      [JsonProperty("orderId")]
public 				long

             orderId
 { get; set; }
      [JsonProperty("resultPageType")]
public 				int

             resultPageType
 { get; set; }
	}
}
