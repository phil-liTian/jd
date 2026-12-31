namespace Mc.Custom.ClientApp.Service.ContractModel.ITC
{
    /// <summary>
    /// ITC商户消费凭证Request
    /// </summary>
    public class ShopConsumeVoucherRequest : BaseRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return MallID + " " + ShopID;
        }
    }
}
