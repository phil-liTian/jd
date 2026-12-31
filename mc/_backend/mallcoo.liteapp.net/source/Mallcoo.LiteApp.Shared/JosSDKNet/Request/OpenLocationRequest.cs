using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class OpenLocationRequest : JdRequestBase<OpenLocationResponse>
    {
                                                                                                                                              public  		string
              lng
 {get; set;}
                                                          
                                                          public  		string
              pin
 {get; set;}
                                                          
                                                          public  		string
              ip
 {get; set;}
                                                          
                                                          public  		string
              lat
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.open.location";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("lng", this.            lng
);
                                                                                                        parameters.Add("pin", this.            pin
);
                                                                                                        parameters.Add("ip", this.            ip
);
                                                                                                        parameters.Add("lat", this.            lat
);
                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

