namespace Mc.Tuan.AllClientService.Entity
{
    /// <summary>
    /// 商场平台支付账号返回参数
    /// </summary>
    public class MallPlatformPayAccountModel
    {
        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 渠道商户号
        /// </summary>
        public string ChannelMchNo { get; set; }
    }
}
