using System.Collections.Generic;

namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{
    /// <summary>
    /// 批次可用商户
    /// </summary>
    public class StockMerchants
    {
        /// <summary>
        /// 可用商户列表
        /// </summary>
        public List<string> data { get; set; }
        public string limit { get; set; }
        public string offset { get; set; }
        public string stock_id { get; set; }
        public int total_count { get; set; }
    }
}