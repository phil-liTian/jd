using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class DetectionImagesRedLineDetectBatchRequest : JdRequestBase<DetectionImagesRedLineDetectBatchResponse>
    {
                                                                                                                                                                                                                public  		string
              timeZone
 {get; set;}
                                                          
                                                                                                                                                       public  		string
              key
 {get; set;}
                                                          
                                                          public  		Object
              value
 {get; set;}
                                                          
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         		public  		string
  detectItem {get; set; }
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 		public  		string
  imageUrl {get; set; }
                                                                                                                                                                                                                    public override string ApiName
            {
                get{return "jingdong.detection.imagesRedLineDetectBatch";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                                                                                                                        parameters.Add("timeZone", this.            timeZone
);
                                                                                                                                                                                                parameters.Add("key", this.            key
);
                                                                                                        parameters.Add("value", this.            value
);
                                                                                                                                                                                                                                        parameters.Add("detectItem", this.            detectItem
);
                                                                                                                                                                        parameters.Add("imageUrl", this.            imageUrl
);
                                                                                                                                                    }
    }
}





        
 

