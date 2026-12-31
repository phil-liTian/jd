using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappIsvGetDevopsPackIdByRequestUuidRequest : JdRequestBase<MiniappIsvGetDevopsPackIdByRequestUuidResponse>
    {
                                                                                  public  		string
              miniAppId
 {get; set;}
                                                          
                                                          public  		string
              uuid
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.isv.getDevopsPackIdByRequestUuid";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("miniAppId", this.            miniAppId
);
                                                                                                        parameters.Add("uuid", this.            uuid
);
                                                                                                    }
    }
}





        
 

