using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class KplOpenPolcenterUnsubscribeorderRequest : JdRequestBase<KplOpenPolcenterUnsubscribeorderResponse>
    {
                                                                                                                                              public  		string
              factoryId
 {get; set;}
                                                          
                                                          public  		string
              clientIp
 {get; set;}
                                                          
                                                          public  		string
              mobile
 {get; set;}
                                                          
                                                          public  		string
              orderNum
 {get; set;}
                                                          
                                                          public  		string
              imei
 {get; set;}
                                                          
                                                          public  		string
              wifiMac
 {get; set;}
                                                          
                                                          public  		string
              bussName
 {get; set;}
                                                          
                                                          public  		string
              androidId
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.kpl.open.polcenter.unsubscribeorder";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("factoryId", this.            factoryId
);
                                                                                                        parameters.Add("clientIp", this.            clientIp
);
                                                                                                        parameters.Add("mobile", this.            mobile
);
                                                                                                        parameters.Add("orderNum", this.            orderNum
);
                                                                                                        parameters.Add("imei", this.            imei
);
                                                                                                        parameters.Add("wifiMac", this.            wifiMac
);
                                                                                                        parameters.Add("bussName", this.            bussName
);
                                                                                                        parameters.Add("androidId", this.            androidId
);
                                                                            }
    }
}





        
 

