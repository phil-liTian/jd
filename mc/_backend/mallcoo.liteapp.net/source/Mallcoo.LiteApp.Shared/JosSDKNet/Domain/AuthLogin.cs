using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class AuthLogin:JdObject{
      [JsonProperty("userType")]
public 				int

             userType
 { get; set; }
      [JsonProperty("status")]
public 				int

             status
 { get; set; }
	}
}
