using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MarketServiceGetRequest : JdRequestBase<MarketServiceGetResponse>
    {
                                                                                  public  		string
                                                                                      serviceCode
 {get; set;}
                                                                                                                                  
                                                          public  		Nullable<long>
              id
 {get; set;}
                                                          
            public override string ApiName
            {
                get{return "jingdong.market.service.get";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("service_code", this.                                                                                    serviceCode
);
                                                                                                        parameters.Add("id", this.            id
);
                                                    }
    }
}





        
 

