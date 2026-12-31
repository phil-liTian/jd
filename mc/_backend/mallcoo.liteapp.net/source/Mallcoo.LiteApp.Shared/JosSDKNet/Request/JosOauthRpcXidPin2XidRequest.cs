using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class JosOauthRpcXidPin2XidRequest : JdRequestBase<JosOauthRpcXidPin2XidResponse>
    {
                                                                                  public  		string
              userPin
 {get; set;}
                                                          
                                                          public  		string
              appKey
 {get; set;}
                                                          
            public override string ApiName
            {
                get{return "jingdong.jos.oauth.rpc.xid.pin2Xid";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("userPin", this.            userPin
);
                                                                                                        parameters.Add("appKey", this.            appKey
);
                                                    }
    }
}





        
 

