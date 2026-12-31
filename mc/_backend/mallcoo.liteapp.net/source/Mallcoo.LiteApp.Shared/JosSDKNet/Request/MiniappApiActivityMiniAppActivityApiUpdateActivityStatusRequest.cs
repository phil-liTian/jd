using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappApiActivityMiniAppActivityApiUpdateActivityStatusRequest : JdRequestBase<MiniappApiActivityMiniAppActivityApiUpdateActivityStatusResponse>
    {
                                                                                                                                                                                                                public  		string
              activityUuid
 {get; set;}
                                                          
                                                          public  		Nullable<int>
              status
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.api.activity.miniAppActivityApi.updateActivityStatus";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                                                                                                                        parameters.Add("activityUuid", this.            activityUuid
);
                                                                                                        parameters.Add("status", this.            status
);
                                                                            }
    }
}





        
 

