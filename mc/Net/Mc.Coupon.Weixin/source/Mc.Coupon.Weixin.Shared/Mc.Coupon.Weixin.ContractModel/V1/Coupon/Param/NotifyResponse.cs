namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon.Param
{
    /// <summary>
    /// 微信回调返回
    /// </summary>
    public class NotifyResponse
    {
        public string code { get; set; }
        public string message { get; set; }
    }
}