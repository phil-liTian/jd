using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIRevenueStructureRequest : BIByMallRequest
    {
        public BIRevenueStructureRequest()
        {
            APIKey = "RevenueStructure";
        }
    }

    public class BIRevenueStructureResponse : BIResponse<BIRevenueStructureModel>
    { }
    public class BIRevenueStructureModel : BITableModel
    {
        /// <summary>
        /// 实收金额总和
        /// </summary>
        public string payment_amount_sum_18001 { get; set; }
        /// <summary>
        /// 优惠
        /// </summary>
        public string total_free_amount_sum_18001 { get; set; }
        public string park_name_dim { get; set; }
    }
}
