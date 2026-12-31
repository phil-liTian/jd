using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class PopFwOrderListwithpageRequest : JdRequestBase<PopFwOrderListwithpageResponse>
    {
                                                                                                                                              public  		Nullable<int>
              pageSize
 {get; set;}
                                                          
                                                                                           public  		string
              fwsPin
 {get; set;}
                                                          
                                                                                           public  		Nullable<int>
              currentPage
 {get; set;}
                                                          
                                                          public  		string
              serviceCode
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.pop.fw.order.listwithpage";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("pageSize", this.            pageSize
);
                                                                                                                                                        parameters.Add("fwsPin", this.            fwsPin
);
                                                                                                                                                        parameters.Add("currentPage", this.            currentPage
);
                                                                                                        parameters.Add("serviceCode", this.            serviceCode
);
                                                                            }
    }
}





        
 

