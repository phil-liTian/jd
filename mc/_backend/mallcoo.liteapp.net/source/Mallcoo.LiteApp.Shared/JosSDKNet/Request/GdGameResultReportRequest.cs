using System;
using System.Collections.Generic;
using Jd.Api.Response;
using Jd.Api.Util;
namespace Jd.Api.Request
{
    public class GdGameResultReportRequest : JdRequestBase<GdGameResultReportResponse>
    {
                                                                                                                                              public  		string
              userPin
 {get; set;}
                                                          
                                                          public  		string
              gameType
 {get; set;}
                                                          
                                                          public  		string
              titleType
 {get; set;}
                                                          
                                                          public  		string
              gameDuration
 {get; set;}
                                                          
                                                          public  		string
              cardTableId
 {get; set;}
                                                          
                                                          public  		string
              firstTour
 {get; set;}
                                                          
                                                          public  		string
              gameResult
 {get; set;}
                                                          
                                                                                           public  		string
              hosting
 {get; set;}
                                                          
                                                          public  		string
                                                                                                                      openIdBuyer
 {get; set;}
                                                                                                                                                          
                                                          public  		string
                                                                                      xidBuyer
 {get; set;}
                                                                                                                                  
                                             public override string ApiName
            {
                get{return "jingdong.gd.game.result.report";}
            }
            protected override void PrepareParam(IDictionary<String, Object> parameters)
            {
                                                                                                                                        parameters.Add("userPin", this.            userPin
);
                                                                                                        parameters.Add("gameType", this.            gameType
);
                                                                                                        parameters.Add("titleType", this.            titleType
);
                                                                                                        parameters.Add("gameDuration", this.            gameDuration
);
                                                                                                        parameters.Add("cardTableId", this.            cardTableId
);
                                                                                                        parameters.Add("firstTour", this.            firstTour
);
                                                                                                        parameters.Add("gameResult", this.            gameResult
);
                                                                                                                                                        parameters.Add("hosting", this.            hosting
);
                                                                                                        parameters.Add("open_id_buyer", this.                                                                                                                    openIdBuyer
);
                                                                                                        parameters.Add("xid_buyer", this.                                                                                    xidBuyer
);
                                                                            }
    }
}





        
 

