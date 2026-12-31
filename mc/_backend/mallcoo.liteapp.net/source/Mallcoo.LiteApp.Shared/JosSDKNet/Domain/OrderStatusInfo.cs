using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class OrderStatusInfo:JdObject{
      [JsonProperty("amount")]
public 				long

             amount
 { get; set; }
      [JsonProperty("refundAmount")]
public 				long

             refundAmount
 { get; set; }
      [JsonProperty("orderStatus")]
public 				int

             orderStatus
 { get; set; }
      [JsonProperty("orderId")]
public 				long

             orderId
 { get; set; }
	}
}
