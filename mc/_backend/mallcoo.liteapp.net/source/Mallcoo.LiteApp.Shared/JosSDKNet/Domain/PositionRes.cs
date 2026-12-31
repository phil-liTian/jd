using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class PositionRes:JdObject{
      [JsonProperty("province")]
public 				string

             province
 { get; set; }
      [JsonProperty("city")]
public 				string

             city
 { get; set; }
      [JsonProperty("cityId")]
public 				string

             cityId
 { get; set; }
      [JsonProperty("pageId")]
public 				string

             pageId
 { get; set; }
      [JsonProperty("provinceId")]
public 				string

             provinceId
 { get; set; }
	}
}
