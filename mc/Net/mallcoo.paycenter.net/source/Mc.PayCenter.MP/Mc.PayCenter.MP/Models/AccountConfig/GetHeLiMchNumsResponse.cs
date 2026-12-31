namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 获取合利宝商户号
    /// </summary>
    public class GetHeLiMchNumsResponse : ResponseModelOld<GetHeLiMchNumsModel>
    {
    }


    public class GetHeLiMchNumsModel
    {

        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 银联商务账号
        /// </summary>
        public string QrUmsMchId { get; set; }
        /// <summary>
        /// 银联商务账号
        /// </summary>
        public string QrAliMchId { get; set; }
        /// <summary>
        /// 银联商务账号
        /// </summary>
        public string QrWxMchId { get; set; }
        /// <summary>
        /// 银联商务账号
        /// </summary>
        public string PosMchId { get; set; }
    }
}