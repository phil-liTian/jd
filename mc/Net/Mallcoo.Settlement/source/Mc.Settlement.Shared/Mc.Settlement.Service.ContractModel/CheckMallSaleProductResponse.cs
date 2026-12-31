namespace Mc.Settlement.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class CheckMallSaleProductResponse : ResponseModel<CheckMallSaleProductModel>
    {

    }


    /// <summary>
    /// 
    /// </summary>
    public class CheckMallSaleProductModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否可用
        /// </summary>
        public bool CanUse { get; set; }

    }
}
