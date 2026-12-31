using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class AlgorithmResult:JdObject{
      [JsonProperty("code")]
public 				int

             code
 { get; set; }
      [JsonProperty("result")]
public 				int

             result
 { get; set; }
      [JsonProperty("reason")]
public 				string

             reason
 { get; set; }
	}
}
