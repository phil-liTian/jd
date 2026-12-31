using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class PartialShipmentGoodsModel:JdObject{
      [JsonProperty("skuUuid")]
public 				string

             skuUuid
 { get; set; }
      [JsonProperty("skuId")]
public 				long

             skuId
 { get; set; }
      [JsonProperty("num")]
public 				long

             num
 { get; set; }
      [JsonProperty("virtualGoodsFulfilmentInfos")]
public 				List<string>

             virtualGoodsFulfilmentInfos
 { get; set; }
	}
}
