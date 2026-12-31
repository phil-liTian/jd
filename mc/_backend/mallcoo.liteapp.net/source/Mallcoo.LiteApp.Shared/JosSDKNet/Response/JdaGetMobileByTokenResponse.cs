using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
			using Jd.Api.Domain;
			namespace Jd.Api.Response
{

public class JdaGetMobileByTokenResponse:JdResponse{
      [JsonProperty("returnType")]
public JdaGetMobileByTokenJsonResult

			 returnType
 { get; set; }
	}
}


public class JdaGetMobileByTokenJsonResult : JsonResult
{

	[JsonProperty("data")]
	public JdaGetMobileByTokenInfo data{get;set;}

}

public class JdaGetMobileByTokenInfo {

	[JsonProperty("mobile")]
	public string mobile { get; set; }
}
