using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class OpenApplyAppointmentRequest : JdRequestBase<OpenApplyAppointmentResponse>
    {
                                                                                                                                              public  		string
              cityName
 {get; set;}
                                                          
                                                                                           public  		string
              sourceType
 {get; set;}
                                                          
                                                          public  		string
              ip
 {get; set;}
                                                          
                                                          public  		string
              appKey
 {get; set;}
                                                          
                                                          public  		string
              tenantCode
 {get; set;}
                                                          
                                                          public  		string
              provinceName
 {get; set;}
                                                          
                                                          public  		string
              productName
 {get; set;}
                                                          
                                                                                                               public override string ApiName
            {
                get{return "jingdong.open.applyAppointment";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("cityName", this.            cityName
);
                                                                                                                                                        parameters.Add("sourceType", this.            sourceType
);
                                                                                                        parameters.Add("ip", this.            ip
);
                                                                                                        parameters.Add("appKey", this.            appKey
);
                                                                                                        parameters.Add("tenantCode", this.            tenantCode
);
                                                                                                        parameters.Add("provinceName", this.            provinceName
);
                                                                                                        parameters.Add("productName", this.            productName
);
                                                                                                                                                                            }
    }
}





        
 

