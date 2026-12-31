using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class OrderPrivacyModel:JdObject{
      [JsonProperty("oderId")]
public 				long

             oderId
 { get; set; }
      [JsonProperty("venderId")]
public 				long

             venderId
 { get; set; }
      [JsonProperty("customerPhone")]
public 				string

             customerPhone
 { get; set; }
      [JsonProperty("consMobilePhone")]
public 				string

             consMobilePhone
 { get; set; }
      [JsonProperty("expiration")]
public 				string

             expiration
 { get; set; }
      [JsonProperty("consMobilePhoneFuzzy")]
public 				string

             consMobilePhoneFuzzy
 { get; set; }
	}
}
