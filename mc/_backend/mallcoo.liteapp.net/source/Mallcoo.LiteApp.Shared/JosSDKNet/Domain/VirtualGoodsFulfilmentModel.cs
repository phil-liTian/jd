using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class VirtualGoodsFulfilmentModel:JdObject{
      [JsonProperty("goodsType")]
public 				string

             goodsType
 { get; set; }
      [JsonProperty("cardDTOs")]
public 				List<string>

             cardDTOs
 { get; set; }
      [JsonProperty("activateContext")]
public 				List<string>

             activateContext
 { get; set; }
      [JsonProperty("others")]
public 				List<string>

             others
 { get; set; }
	}
}
