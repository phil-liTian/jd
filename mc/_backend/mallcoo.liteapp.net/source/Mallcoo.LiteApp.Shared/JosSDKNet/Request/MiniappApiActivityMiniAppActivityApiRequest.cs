using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappApiActivityMiniAppActivityApiRequest : JdRequestBase<MiniappApiActivityMiniAppActivityApiResponse>
    {
                                                                                                                                              public  		string
              activityMsg
 {get; set;}
                                                          
                                                                                           public  		string
              name
 {get; set;}
                                                          
                                                                                           public  		Nullable<DateTime>
              startTime
 {get; set;}
                                                          
                                                          public  		Nullable<DateTime>
              endTime
 {get; set;}
                                                          
                                                          public  		string
              activityUuid
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              scene
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.api.activity.MiniAppActivityApi";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("activityMsg", this.            activityMsg
);
                                                                                                                                                        parameters.Add("name", this.            name
);
                                                                                                                                                        parameters.Add("startTime", this.            startTime
);
                                                                                                        parameters.Add("endTime", this.            endTime
);
                                                                                                        parameters.Add("activityUuid", this.            activityUuid
);
                                                                                                        parameters.Add("scene", this.            scene
);
                                                                            }
    }
}





        
 

