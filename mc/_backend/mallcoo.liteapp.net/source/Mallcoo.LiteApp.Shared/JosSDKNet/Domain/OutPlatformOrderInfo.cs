using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class OutPlatformOrderInfo:JdObject{
      [JsonProperty("ctpOrderId")]
public 				string

             ctpOrderId
 { get; set; }
      [JsonProperty("ctpParentOrderId")]
public 				string

             ctpParentOrderId
 { get; set; }
      [JsonProperty("ctpShopId")]
public 				string

             ctpShopId
 { get; set; }
      [JsonProperty("ctpWhere")]
public 				string

             ctpWhere
 { get; set; }
      [JsonProperty("ctpName")]
public 				string

             ctpName
 { get; set; }
      [JsonProperty("ctpMobile")]
public 				string

             ctpMobile
 { get; set; }
	}
}
