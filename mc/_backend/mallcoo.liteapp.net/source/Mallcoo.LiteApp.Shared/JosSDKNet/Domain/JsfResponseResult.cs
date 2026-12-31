using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class JsfResponseResult:JdObject{
      [JsonProperty("mixUserInfo")]
public 				MixUserInfo

             mixUserInfo
 { get; set; }
      [JsonProperty("code")]
public 				object

             code
 { get; set; }
      [JsonProperty("error")]
public 				object

             error
 { get; set; }
	}
}
