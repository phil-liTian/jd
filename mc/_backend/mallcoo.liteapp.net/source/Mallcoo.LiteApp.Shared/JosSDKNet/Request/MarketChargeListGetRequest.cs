using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MarketChargeListGetRequest : JdRequestBase<MarketChargeListGetResponse>
    {
                                                                                  public  		string
                                                                                      serviceCode
 {get; set;}
                                                                                                                                  
                                                          public  		Nullable<long>
                                                                                      serviceId
 {get; set;}
                                                                                                                                  
            public override string ApiName
            {
                get{return "jingdong.market.charge.list.get";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("service_code", this.                                                                                    serviceCode
);
                                                                                                        parameters.Add("service_id", this.                                                                                    serviceId
);
                                                    }
    }
}





        
 

