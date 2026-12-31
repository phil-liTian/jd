namespace Mc.Tuan.AllClientService.Entity.Pay
{
    internal class PayChannelSupportListResponse
    {
        /// <summary>
        /// 支付渠道列表
        /// </summary>
        public List<SupportPayChannelModel> PayChannelList { get; set; }
    }

    /// <summary>
    /// 支持的支付渠道信息
    /// </summary>
    public class SupportPayChannelModel
    {
        /// <summary>
        /// 支付时显示的名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 支付渠道值值
        /// </summary>
        public int Channel { get; set; }
    }
}
