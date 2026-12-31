using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class DdPushRequest : JdRequestBase<DdPushResponse>
    {
                                                                                                                                                                               public  		string
              data
 {get; set;}
                                                          
                                                          public  		string
              type
 {get; set;}
                                                          
                                                          public  		string
              openId
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.dd.push";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                                                                        parameters.Add("data", this.            data
);
                                                                                                        parameters.Add("type", this.            type
);
                                                                                                        parameters.Add("openId", this.            openId
);
                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

