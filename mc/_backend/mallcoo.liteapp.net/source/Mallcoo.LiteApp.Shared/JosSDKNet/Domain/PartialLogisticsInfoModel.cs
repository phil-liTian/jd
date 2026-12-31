using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class PartialLogisticsInfoModel:JdObject{
      [JsonProperty("shipmentId")]
public 				int

             shipmentId
 { get; set; }
      [JsonProperty("logicId")]
public 				string

             logicId
 { get; set; }
      [JsonProperty("waybillId")]
public 				string

             waybillId
 { get; set; }
      [JsonProperty("packageNum")]
public 				int

             packageNum
 { get; set; }
      [JsonProperty("shipmentTime")]
public 				long

             shipmentTime
 { get; set; }
      [JsonProperty("shipmentModifyTime")]
public 				long

             shipmentModifyTime
 { get; set; }
      [JsonProperty("skus")]
public 				List<string>

             skus
 { get; set; }
	}
}
