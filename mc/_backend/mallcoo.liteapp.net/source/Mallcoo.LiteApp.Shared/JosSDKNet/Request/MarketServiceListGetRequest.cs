using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MarketServiceListGetRequest : JdRequestBase<MarketServiceListGetResponse>
    {
                                                                                                                                              public  		Nullable<int>
                                                                                      pageSize
 {get; set;}
                                                                                                                                  
                                                          public  		Nullable<int>
              page
 {get; set;}
                                                          
                                                          public  		Nullable<int>
                                                                                      serviceStatus
 {get; set;}
                                                                                                                                  
                                                          public  		Nullable<DateTime>
                                                                                      startDate
 {get; set;}
                                                                                                                                  
                                                          public  		Nullable<DateTime>
                                                                                      endDate
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.market.service.list.get";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("page_size", this.                                                                                    pageSize
);
                                                                                                        parameters.Add("page", this.            page
);
                                                                                                        parameters.Add("service_status", this.                                                                                    serviceStatus
);
                                                                                                        parameters.Add("start_date", this.                                                                                    startDate
);
                                                                                                        parameters.Add("end_date", this.                                                                                    endDate
);
                                                                            }
    }
}





        
 

