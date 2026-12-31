namespace Mc.Tuan.API.ContractModel.Order
{

    public class PayModel
    {
        ///// <summary>
        ///// 支付地址
        ///// </summary>
        //public string PayUrl { get; set; }
        /// <summary>
        /// 支付信息
        /// </summary>
        //public JObject PayInfo { get; set; }

        public string sn { get; set; }

        public long oid { get; set; }

        public string no { get; set; }

        public string ct { get; set; }
        #region 微信开放平台返回值
        /// <summary>
        /// appid
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// appkey
        /// </summary>
        public string appKey { get; set; }

        /// <summary>
        /// partnerid
        /// </summary>
        public string partnerId { get; set; }

        /// <summary>
        /// 预支付订单号
        /// </summary>
        public string prepayId { get; set; }

        /// <summary>
        /// noncestr
        /// </summary>
        public string nonceStr { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string timeStamp { get; set; }

        /// <summary>
        /// package md5摘要
        /// </summary>
        public string packageValue { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }
        #endregion
    }

    /// <summary>
    /// 支付响应
    /// </summary>
    public class PayResponse : ResponseModel<PayModel>
    {
        
    }

    
}
