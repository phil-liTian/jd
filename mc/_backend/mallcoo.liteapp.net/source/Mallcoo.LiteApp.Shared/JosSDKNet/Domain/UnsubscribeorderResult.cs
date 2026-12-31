using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class UnsubscribeorderResult:JdObject{
      [JsonProperty("result")]
public 				bool

             result
 { get; set; }
      [JsonProperty("message")]
public 				string

             message
 { get; set; }
	}
}
