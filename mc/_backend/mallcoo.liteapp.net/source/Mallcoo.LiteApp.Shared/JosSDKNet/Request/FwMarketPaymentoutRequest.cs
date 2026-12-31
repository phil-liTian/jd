using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class FwMarketPaymentoutRequest : JdRequestBase<FwMarketPaymentoutResponse>
    {
                                                                                                                                              public  		string
              requestNo
 {get; set;}
                                                          
                                                                                                                                                                                                                                                                                                                                                                                             		public  		Nullable<long>
  activityId {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		string
  appId {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		Nullable<long>
  price {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  	    Nullable<bool>
  isMainService {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		Nullable<int>
  serviceCycle {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		Nullable<long>
  skuId {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		string
  serviceCode {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		Nullable<int>
  orderNum {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		string
  itemCode {get; set; }
                                                                                                                                                                                                                                                                                                                         		public  		Nullable<long>
  outOrderId {get; set; }
                                                                                                                                                                                                                                                            public  		Object
              value1
 {get; set;}
                                                          
                                                                                           public  		Nullable<int>
              resultPageType
 {get; set;}
                                                          
                                                          public  		string
              successUrl
 {get; set;}
                                                          
                                                                                                                                                       public  		string
              ip
 {get; set;}
                                                          
                                                                              public override string ApiName
            {
                get{return "jingdong.fw.market.paymentout";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("requestNo", this.            requestNo
);
                                                                                                                                                                                                                                        parameters.Add("activityId", this.            activityId
);
                                                                                                        parameters.Add("appId", this.            appId
);
                                                                                                        parameters.Add("price", this.            price
);
                                                                                                        parameters.Add("isMainService", this.            isMainService
);
                                                                                                        parameters.Add("serviceCycle", this.            serviceCycle
);
                                                                                                        parameters.Add("skuId", this.            skuId
);
                                                                                                        parameters.Add("serviceCode", this.            serviceCode
);
                                                                                                        parameters.Add("orderNum", this.            orderNum
);
                                                                                                        parameters.Add("itemCode", this.            itemCode
);
                                                                                                        parameters.Add("outOrderId", this.            outOrderId
);
                                                                                                                                                                                                parameters.Add("value1", this.            value1
);
                                                                                                                                parameters.Add("resultPageType", this.            resultPageType
);
                                                                                                        parameters.Add("successUrl", this.            successUrl
);
                                                                                                                                                                                                parameters.Add("ip", this.            ip
);
                                                                                                    }
    }
}





        
 

