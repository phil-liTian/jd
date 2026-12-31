namespace Mc.PayCenter.SDK.WxBusinessPay.Response
{
    public class WxModifySettleMentResponse : WxBusinessResponseBase
    {
        /// <summary>
        /// 申请码	
        /// </summary>
        [HttpParam("application_no")]
        public string application_no { get; set; }
    }
}
