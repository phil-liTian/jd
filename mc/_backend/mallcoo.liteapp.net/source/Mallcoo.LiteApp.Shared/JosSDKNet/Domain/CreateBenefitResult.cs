using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class CreateBenefitResult:JdObject{
      [JsonProperty("status")]
public 				int

             status
 { get; set; }
	}
}
