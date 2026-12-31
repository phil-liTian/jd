using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappIsvCreatedMiniAppExperVersionRequest : JdRequestBase<MiniappIsvCreatedMiniAppExperVersionResponse>
    {
                                                                                  public  		string
              miniAppId
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              devId
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.isv.createdMiniAppExperVersion";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("miniAppId", this.            miniAppId
);
                                                                                                        parameters.Add("devId", this.            devId
);
                                                                                                    }
    }
}





        
 

