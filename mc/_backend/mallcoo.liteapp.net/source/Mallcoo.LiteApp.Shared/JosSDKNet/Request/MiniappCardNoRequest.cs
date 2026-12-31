using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappCardNoRequest : JdRequestBase<MiniappCardNoResponse>
    {
                                                                                                                                              public  		string
              credentialsNo
 {get; set;}
                                                          
                                                          public  		string
              userId
 {get; set;}
                                                          
                                                                                           public  		string
              name
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              type
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.cardNo";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("credentialsNo", this.            credentialsNo
);
                                                                                                        parameters.Add("userId", this.            userId
);
                                                                                                                                                        parameters.Add("name", this.            name
);
                                                                                                        parameters.Add("type", this.            type
);
                                                                            }
    }
}





        
 

