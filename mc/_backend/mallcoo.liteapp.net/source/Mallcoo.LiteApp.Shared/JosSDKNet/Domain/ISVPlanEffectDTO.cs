using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
using Jd.Api.Domain;
namespace Jd.Api.Domain
{

[Serializable]
public class ISVPlanEffectDTO:JdObject{
      [JsonProperty("exposure")]
public 				long

             exposure
 { get; set; }
      [JsonProperty("planName")]
public 				string

             planName
 { get; set; }
      [JsonProperty("platform")]
public 				int

             platform
 { get; set; }
      [JsonProperty("couponTakenNum")]
public 				long

             couponTakenNum
 { get; set; }
      [JsonProperty("pullNewer")]
public 				int

             pullNewer
 { get; set; }
      [JsonProperty("repurchase")]
public 				int

             repurchase
 { get; set; }
      [JsonProperty("batchId")]
public 				long

             batchId
 { get; set; }
      [JsonProperty("couponUseNum")]
public 				long

             couponUseNum
 { get; set; }
      [JsonProperty("planId")]
public 				long

             planId
 { get; set; }
      [JsonProperty("couponUseUserRate")]
public 				double

             couponUseUserRate
 { get; set; }
      [JsonProperty("exposurePersonCount")]
public 				long

             exposurePersonCount
 { get; set; }
      [JsonProperty("couponTakenPersonNum")]
public 				long

             couponTakenPersonNum
 { get; set; }
      [JsonProperty("clickNum")]
public 				long

             clickNum
 { get; set; }
      [JsonProperty("caliber")]
public 				int

             caliber
 { get; set; }
      [JsonProperty("planBeginTime")]
public 				DateTime

             planBeginTime
 { get; set; }
      [JsonProperty("couponTakenRate")]
public 				double

             couponTakenRate
 { get; set; }
      [JsonProperty("channel")]
public 				int

             channel
 { get; set; }
      [JsonProperty("couponUseUserNum")]
public 				long

             couponUseUserNum
 { get; set; }
	}
}
