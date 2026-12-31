using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniAppInsertVenderRequest : JdRequestBase<MiniAppInsertVenderResponse>
    {
                                                                                                                                              public  		string
              appId
 {get; set;}
                                                          
                                                                              public override string ApiName
            {
                get{return "jingdong.miniAppInsertVender";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("appId", this.            appId
);
                                                                                                                            }
    }
}





        
 

