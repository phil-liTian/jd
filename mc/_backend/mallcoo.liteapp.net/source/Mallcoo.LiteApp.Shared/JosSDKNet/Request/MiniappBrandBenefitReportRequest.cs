using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappBrandBenefitReportRequest : JdRequestBase<MiniappBrandBenefitReportResponse>
    {
                                                                                                                                              public  		string
              benId
 {get; set;}
                                                          
                                                          public  		string
              benState
 {get; set;}
                                                          
                                                          public  		string
              openId
 {get; set;}
                                                          
                                                          public  		string
              benType
 {get; set;}
                                                          
                                                          public  		string
              benNo
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              reportTime
 {get; set;}
                                                          
                                                                                           public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.brand.benefit.report";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("benId", this.            benId
);
                                                                                                        parameters.Add("benState", this.            benState
);
                                                                                                        parameters.Add("openId", this.            openId
);
                                                                                                        parameters.Add("benType", this.            benType
);
                                                                                                        parameters.Add("benNo", this.            benNo
);
                                                                                                        parameters.Add("reportTime", this.            reportTime
);
                                                                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

