using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MktSmartstrategyIntelligentisvSubmitISVPlanRequest : JdRequestBase<MktSmartstrategyIntelligentisvSubmitISVPlanResponse>
    {
                                                                                                                                              public  		string
              targetThirdCateIds
 {get; set;}
                                                          
                                                          public  		string
              planName
 {get; set;}
                                                          
                                                          public  		string
              targetSecondCateIds
 {get; set;}
                                                          
                                                          public  		string
              targetFirstCateIds
 {get; set;}
                                                          
                                                          public  		string
              multiChannels
 {get; set;}
                                                          
                                                          public  		string
              pin
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              pullNewer
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              planBeginTime
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              repurchase
 {get; set;}
                                                          
                                                          public  		string
              putKey
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              catePopStrategy
 {get; set;}
                                                          
                                                          public  		Nullable<long>
              planEndTime
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              campus
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.mkt.smartstrategy.intelligentisv.submitISVPlan";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("targetThirdCateIds", this.            targetThirdCateIds
);
                                                                                                        parameters.Add("planName", this.            planName
);
                                                                                                        parameters.Add("targetSecondCateIds", this.            targetSecondCateIds
);
                                                                                                        parameters.Add("targetFirstCateIds", this.            targetFirstCateIds
);
                                                                                                        parameters.Add("multiChannels", this.            multiChannels
);
                                                                                                        parameters.Add("pin", this.            pin
);
                                                                                                        parameters.Add("pullNewer", this.            pullNewer
);
                                                                                                        parameters.Add("planBeginTime", this.            planBeginTime
);
                                                                                                        parameters.Add("repurchase", this.            repurchase
);
                                                                                                        parameters.Add("putKey", this.            putKey
);
                                                                                                        parameters.Add("catePopStrategy", this.            catePopStrategy
);
                                                                                                        parameters.Add("planEndTime", this.            planEndTime
);
                                                                                                        parameters.Add("campus", this.            campus
);
                                                                            }
    }
}





        
 

