using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using Newtonsoft.Json;
			using Jd.Api.Domain;
			namespace Jd.Api.Response
{

public class VenderAuthFindUserResponse:JdResponse{
      [JsonProperty("result")]
public 				AuthLoginResult

             result
 { get; set; }
	}
}
