using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class YipOrderAddCartForeignGoldRequest : JdRequestBase<YipOrderAddCartForeignGoldResponse>
    {
                                                                                  public  		string
              thirdPartyParam
 {get; set;}
                                                          
            public override string ApiName
            {
                get{return "jingdong.yip.order.addCartForeignGold";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("thirdPartyParam", this.            thirdPartyParam
);
                                                    }
    }
}





        
 

