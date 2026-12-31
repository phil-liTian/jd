using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappIsvCommitMiniAppDevVersionRequest : JdRequestBase<MiniappIsvCommitMiniAppDevVersionResponse>
    {
                                                                                                                                              public  		string
              IsvAppId
 {get; set;}
                                                          
                                                          public  		string
              appId
 {get; set;}
                                                          
                                                          public  		string
              packageId
 {get; set;}
                                                          
                                                          public  		string
              description
 {get; set;}
                                                          
                                                          public  		string
              versionName
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.isv.commitMiniAppDevVersion";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("IsvAppId", this.            IsvAppId
);
                                                                                                        parameters.Add("appId", this.            appId
);
                                                                                                        parameters.Add("packageId", this.            packageId
);
                                                                                                        parameters.Add("description", this.            description
);
                                                                                                        parameters.Add("versionName", this.            versionName
);
                                                                            }
    }
}





        
 

