using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class JmOrderGetPayUrlRequest : JdRequestBase<JmOrderGetPayUrlResponse>
    {
                                                                                                                                                                               public  		string
              serviceCode
 {get; set;}
                                                          
                                                          public  		string
              accessCode
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              orderNum
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              skuId
 {get; set;}
                                                          
                                                          public  		string
              clientIp
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.jm.order.getPayUrl";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                                                                        parameters.Add("serviceCode", this.            serviceCode
);
                                                                                                        parameters.Add("accessCode", this.            accessCode
);
                                                                                                        parameters.Add("orderNum", this.            orderNum
);
                                                                                                        parameters.Add("skuId", this.            skuId
);
                                                                                                        parameters.Add("clientIp", this.            clientIp
);
                                                                            }
    }
}





        
 

