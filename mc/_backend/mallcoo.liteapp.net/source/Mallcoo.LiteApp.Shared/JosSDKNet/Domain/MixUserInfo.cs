using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class MixUserInfo:JdObject{
      [JsonProperty("xId")]
public 				string

             xId
 { get; set; }
      [JsonProperty("unionId")]
public 				string

             unionId
 { get; set; }
      [JsonProperty("openId")]
public 				string

             openId
 { get; set; }
	}
}
