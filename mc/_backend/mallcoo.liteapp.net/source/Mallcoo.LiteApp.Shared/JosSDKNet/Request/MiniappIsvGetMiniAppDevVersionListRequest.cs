using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappIsvGetMiniAppDevVersionListRequest : JdRequestBase<MiniappIsvGetMiniAppDevVersionListResponse>
    {
                                                                                  public  		string
              miniAppId
 {get; set;}
                                                          
                                                          public  		string
              IsvAppId
 {get; set;}
                                                          
            public override string ApiName
            {
                get{return "jingdong.miniapp.isv.getMiniAppDevVersionList";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("miniAppId", this.            miniAppId
);
                                                                                                        parameters.Add("IsvAppId", this.            IsvAppId
);
                                                    }
    }
}





        
 

