using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class PageCountDTO:JdObject{
      [JsonProperty("total")]
public 				int

             total
 { get; set; }
      [JsonProperty("current")]
public 				int

             current
 { get; set; }
      [JsonProperty("pageCount")]
public 				int

             pageCount
 { get; set; }
      [JsonProperty("pageSize")]
public 				int

             pageSize
 { get; set; }
	}
}
