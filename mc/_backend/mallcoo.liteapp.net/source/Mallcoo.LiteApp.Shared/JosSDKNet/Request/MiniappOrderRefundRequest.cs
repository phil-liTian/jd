using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappOrderRefundRequest : JdRequestBase<MiniappOrderRefundResponse>
    {
                                                                                                                                              public  		string
              openId
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              refundAmount
 {get; set;}
                                                          
                                                          public  		string
              refundUuid
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              orderId
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.order.refund";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("openId", this.            openId
);
                                                                                                        parameters.Add("refundAmount", this.            refundAmount
);
                                                                                                        parameters.Add("refundUuid", this.            refundUuid
);
                                                                                                        parameters.Add("orderId", this.            orderId
);
                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

