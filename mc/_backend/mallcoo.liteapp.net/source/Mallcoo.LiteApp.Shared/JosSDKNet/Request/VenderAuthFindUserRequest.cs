using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class VenderAuthFindUserRequest : JdRequestBase<VenderAuthFindUserResponse>
    {
                                                                                  public  		string
              pin
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdSeller
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidSeller
 {get; set;}
                                                                                                                                  
            public override string ApiName
            {
                get{return "jingdong.vender.auth.findUser";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("pin", this.            pin
);
                                                                                                        parameters.Add("open_id_seller", this.                                                                                                                    openIdSeller
);
                                                                                                        parameters.Add("xid_seller", this.                                                                                    xidSeller
);
                                                    }
    }
}





        
 

