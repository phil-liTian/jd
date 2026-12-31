using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class CardModel:JdObject{
      [JsonProperty("cardNumber")]
public 				string

             cardNumber
 { get; set; }
      [JsonProperty("cardPassword")]
public 				string

             cardPassword
 { get; set; }
	}
}
