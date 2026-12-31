using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappRefundRequest : JdRequestBase<MiniappRefundResponse>
    {
                                                                                                                                              public  		string
              userId
 {get; set;}
                                                          
                                                          public  		string
              refundUuid
 {get; set;}
                                                          
                                                          public  	    Nullable<bool>
              isHalfRefund
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              orderId
 {get; set;}
                                                          
                                                                                           public  		Nullable<long>
              refundAmount
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.refund";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("userId", this.            userId
);
                                                                                                        parameters.Add("refundUuid", this.            refundUuid
);
                                                                                                        parameters.Add("isHalfRefund", this.            isHalfRefund
);
                                                                                                        parameters.Add("orderId", this.            orderId
);
                                                                                                                                                        parameters.Add("refundAmount", this.            refundAmount
);
                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

