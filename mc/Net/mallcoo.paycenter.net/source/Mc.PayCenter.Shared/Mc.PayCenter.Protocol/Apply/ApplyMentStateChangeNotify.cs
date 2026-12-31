namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 进件状态变更通知
    /// </summary>
    public class ApplyMentStateChangeNotify
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
