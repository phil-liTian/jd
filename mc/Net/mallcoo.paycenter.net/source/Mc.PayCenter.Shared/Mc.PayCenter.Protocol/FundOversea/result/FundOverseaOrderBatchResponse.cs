using System.Collections.Generic;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 
    /// </summary>
    public class FundOverseaOrderBatchResponse
    {

        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public long TotalAmount { get; set; }

        /// <summary>
        /// 临时出境单Id
        /// </summary>
        public string TempFundOverseaOrderId { get; set; }

        /// <summary>
        /// 出境数据列表
        /// </summary>
        public List<FundOverseaOrderApplyModel> FundOverseaDataList { get; set; }
    }


    /// <summary>
    /// 
    /// </summary>
    public class FundOverseaOrderApplyModel
    {

        /// <summary>
        /// 出境单记录Id
        /// </summary>
        public string FundOverseaOrderRecordId { get; set; }
        /// <summary>
        /// 出境单Id
        /// </summary>
        public string FundOverseaOrderId { get; set; }
    }
}




