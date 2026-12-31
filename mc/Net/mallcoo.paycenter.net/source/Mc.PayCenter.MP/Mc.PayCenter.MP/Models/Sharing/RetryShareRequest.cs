namespace Mc.PayCenter.MP.Models
{
    public class RetryShareRequest
    {
        /// <summary>
        /// 分账订单Id
        /// </summary>
        public string ShareOrderId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}