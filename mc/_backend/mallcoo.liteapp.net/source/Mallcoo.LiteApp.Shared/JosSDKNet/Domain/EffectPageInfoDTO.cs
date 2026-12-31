using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class EffectPageInfoDTO:JdObject{
      [JsonProperty("records")]
public 				List<string>

             records
 { get; set; }
      [JsonProperty("page")]
public 				PageCountDTO

             page
 { get; set; }
	}
}
