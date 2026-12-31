using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappCiServiceExperienceRequest : JdRequestBase<MiniappCiServiceExperienceResponse>
    {
                                                                                  public  		Nullable<long>
              packId
 {get; set;}
                                                          
                                                                                           public  		string
              token
 {get; set;}
                                                          
            public override string ApiName
            {
                get{return "jingdong.miniapp.ci.service.experience";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("packId", this.            packId
);
                                                                                                                                                        parameters.Add("token", this.            token
);
                                                    }
    }
}





        
 

