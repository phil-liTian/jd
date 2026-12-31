using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class JdaGetMobileByTokenRequest : JdRequestBase<JdaGetMobileByTokenResponse>
    {
                                                                                                                   public  		string
                                                                                      appId
 {get; set;}
                                                                                                                                  
            public override string ApiName
            {
                get{return "jingdong.jda.getMobileByToken";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                                parameters.Add("app_id", this.                                                                                    appId
);
                                                    }
    }
}





        
 

