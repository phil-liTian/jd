using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class VenderInfo:JdObject{
      [JsonProperty("venderName")]
public 				string

             venderName
 { get; set; }
      [JsonProperty("shopId")]
public 				long

             shopId
 { get; set; }
      [JsonProperty("shopName")]
public 				string

             shopName
 { get; set; }
	}
}
