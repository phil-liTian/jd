using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class VersionIsvBO:JdObject{
      [JsonProperty("devId")]
public 				string

             devId
 { get; set; }
      [JsonProperty("isExperience")]
public 				bool

             isExperience
 { get; set; }
      [JsonProperty("description")]
public 				string

             description
 { get; set; }
      [JsonProperty("versionName")]
public 				string

             versionName
 { get; set; }
	}
}
