using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class PageResult:JdObject{
      [JsonProperty("totalPage")]
public 				int

             totalPage
 { get; set; }
      [JsonProperty("pageSize")]
public 				int

             pageSize
 { get; set; }
      [JsonProperty("errorCode")]
public 				int

             errorCode
 { get; set; }
      [JsonProperty("currentPage")]
public 				int

             currentPage
 { get; set; }
      [JsonProperty("totalCount")]
public 				int

             totalCount
 { get; set; }
      [JsonProperty("isSuccess")]
public 					bool

             isSuccess
 { get; set; }
      [JsonProperty("errorMsg")]
public 				string

             errorMsg
 { get; set; }
      [JsonProperty("orderList")]
public 				List<string>

             orderList
 { get; set; }
	}
}
