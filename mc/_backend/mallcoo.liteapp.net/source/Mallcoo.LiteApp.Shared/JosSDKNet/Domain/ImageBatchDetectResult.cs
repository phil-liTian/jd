using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class ImageBatchDetectResult:JdObject{
      [JsonProperty("resultMap")]
public 					Dictionary<string, object>

             resultMap
 { get; set; }
      [JsonProperty("imagesDetectResult")]
public 					Dictionary<string, object>

             imagesDetectResult
 { get; set; }
      [JsonProperty("safe")]
public 				bool

             safe
 { get; set; }
	}
}
