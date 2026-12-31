using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappIsvRevokeMiniAppCheckVersionRequest : JdRequestBase<MiniappIsvRevokeMiniAppCheckVersionResponse>
    {
                                                                                  public  		string
              miniAppId
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.isv.revokeMiniAppCheckVersion";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("miniAppId", this.            miniAppId
);
                                                                                                    }
    }
}





        
 

