namespace Mc.Gift.ClientApp.Service.Risk
{
    public class GiftRiskOptions
    {
        public string ServiceBaseUrl { get; set; } = "http://risk-service.middleware/";
        public string SlideCaptchaService { get; set; } = "http://slidecaptcha-service-mallcoo-cn.core-basicservice/";
        public string ReportExchange { get; set; } = "mbp.riskcenter.topic";
        public string ReportRoutingKey { get; set; } = "mbp.riskcenter.RISK_DISPOSAL_RESULT";
    }
}
