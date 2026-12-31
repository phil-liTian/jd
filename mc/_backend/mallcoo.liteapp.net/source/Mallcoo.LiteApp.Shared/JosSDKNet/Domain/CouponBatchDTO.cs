using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class CouponBatchDTO:JdObject{
      [JsonProperty("couponStyle")]
public 				int

             couponStyle
 { get; set; }
      [JsonProperty("couponKind")]
public 				int

             couponKind
 { get; set; }
      [JsonProperty("couponType")]
public 				int

             couponType
 { get; set; }
      [JsonProperty("limitStr")]
public 				string

             limitStr
 { get; set; }
      [JsonProperty("beginTime")]
public 				DateTime

             beginTime
 { get; set; }
      [JsonProperty("batchId")]
public 				long

             batchId
 { get; set; }
      [JsonProperty("endTime")]
public 				DateTime

             endTime
 { get; set; }
      [JsonProperty("discount")]
public 					string

             discount
 { get; set; }
      [JsonProperty("activityBeginTime")]
public 				DateTime

             activityBeginTime
 { get; set; }
      [JsonProperty("quota")]
public 					string

             quota
 { get; set; }
      [JsonProperty("activityEndTime")]
public 				DateTime

             activityEndTime
 { get; set; }
      [JsonProperty("addDays")]
public 				int

             addDays
 { get; set; }
      [JsonProperty("couponTitle")]
public 				string

             couponTitle
 { get; set; }
      [JsonProperty("yn")]
public 				int

             yn
 { get; set; }
      [JsonProperty("expireType")]
public 				int

             expireType
 { get; set; }
	}
}
