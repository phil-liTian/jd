using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class Map:JdObject{
      [JsonProperty("orderSubjectValue")]
public 				string

             orderSubjectValue
 { get; set; }
      [JsonProperty("orderSubjectType")]
public 				string

             orderSubjectType
 { get; set; }
	}
}
