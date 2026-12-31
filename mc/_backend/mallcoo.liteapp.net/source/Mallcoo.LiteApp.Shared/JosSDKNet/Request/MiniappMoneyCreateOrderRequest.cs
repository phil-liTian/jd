using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class MiniappMoneyCreateOrderRequest : JdRequestBase<MiniappMoneyCreateOrderResponse>
    {
                                                                                  public  		string
              encrypt
 {get; set;}
                                                          
                                             public override string ApiName
            {
                get{return "jingdong.miniapp.money.createOrder";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                parameters.Add("encrypt", this.            encrypt
);
                                                                                                    }
    }
}





        
 

