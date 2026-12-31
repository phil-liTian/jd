using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappOrderCreatedRequest : JdRequestBase<MiniappOrderCreatedResponse>
    {
                                                                                                                                              public  		Nullable<long>
              totalFee
 {get; set;}
                                                          
                                                          public  		string
              skuName
 {get; set;}
                                                          
                                                                                           public  		string
              openId
 {get; set;}
                                                          
                                                          public  		string
              callBackUrl
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.order.created";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("totalFee", this.            totalFee
);
                                                                                                        parameters.Add("skuName", this.            skuName
);
                                                                                                                                                        parameters.Add("openId", this.            openId
);
                                                                                                        parameters.Add("callBackUrl", this.            callBackUrl
);
                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

