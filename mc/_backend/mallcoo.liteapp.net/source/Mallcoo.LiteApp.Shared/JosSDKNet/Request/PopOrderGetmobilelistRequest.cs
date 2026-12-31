using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class PopOrderGetmobilelistRequest : JdRequestBase<PopOrderGetmobilelistResponse>
    {
                                                                                                                                                                                                                                                 public  		string
              appName
 {get; set;}
                                                          
                                                          public  		string
              region
 {get; set;}
                                                          
                                                                                                                                                                                                                                                                                                                                                           		public  		string
  orderId {get; set; }
                                                                                                                                                                                                public  		Nullable<int>
              expiration
 {get; set;}
                                                          
                                                          public  		string
              orderType
 {get; set;}
                                                          
                                                                              public override string ApiName
            {
                get{return "jingdong.pop.order.getmobilelist";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                                                                                                                                                                        parameters.Add("appName", this.            appName
);
                                                                                                        parameters.Add("region", this.            region
);
                                                                                                                                                parameters.Add("orderId", this.            orderId
);
                                                                                                                                parameters.Add("expiration", this.            expiration
);
                                                                                                        parameters.Add("orderType", this.            orderType
);
                                                                                                                            }
    }
}





        
 

