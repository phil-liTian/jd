using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class ServiceMongoDBVO:JdObject{
      [JsonProperty("service_id")]
public 				long

                                                                                     serviceId
 { get; set; }
      [JsonProperty("service_code")]
public 				string

                                                                                     serviceCode
 { get; set; }
      [JsonProperty("success_case")]
public 				string

                                                                                     successCase
 { get; set; }
      [JsonProperty("service_tutorial")]
public 				string

                                                                                     serviceTutorial
 { get; set; }
      [JsonProperty("service_desc")]
public 				string

                                                                                     serviceDesc
 { get; set; }
      [JsonProperty("service_detail_url")]
public 				string

                                                                                                                     serviceDetailUrl
 { get; set; }
      [JsonProperty("modified")]
public 				string

             modified
 { get; set; }
	}
}
