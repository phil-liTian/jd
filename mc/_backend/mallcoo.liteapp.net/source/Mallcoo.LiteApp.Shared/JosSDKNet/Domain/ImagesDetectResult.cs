using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class ImagesDetectResult:JdObject{
      [JsonProperty("porn")]
public 				int

             porn
 { get; set; }
      [JsonProperty("pornScore")]
public 				double

             pornScore
 { get; set; }
      [JsonProperty("referPornThreshold")]
public 				double

             referPornThreshold
 { get; set; }
      [JsonProperty("vulgar")]
public 				int

             vulgar
 { get; set; }
      [JsonProperty("vulgarScore")]
public 				double

             vulgarScore
 { get; set; }
      [JsonProperty("referVulgarThreshold")]
public 				double

             referVulgarThreshold
 { get; set; }
      [JsonProperty("sensitive")]
public 				bool

             sensitive
 { get; set; }
      [JsonProperty("sensitiveWords")]
public 				string

             sensitiveWords
 { get; set; }
      [JsonProperty("marks")]
public 				string

             marks
 { get; set; }
      [JsonProperty("govFace")]
public 				bool

             govFace
 { get; set; }
      [JsonProperty("name")]
public 				string

             name
 { get; set; }
	}
}
