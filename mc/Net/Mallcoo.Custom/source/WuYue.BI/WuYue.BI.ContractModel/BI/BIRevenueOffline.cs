using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIRevenueOfflineRequest : BIByMallRequest
    {
        public BIRevenueOfflineRequest()
        {
            APIKey = "RevenueOffline";
            FilterConditions[0].Conditions.Add(new BIConditionModel()
            {
                Code = "payment_type",
                Operator = "in",
                Values = new[] { "线下" }
            });
        }
    }

    public class BIRevenueOfflineResponse : BIResponse<BIRevenueOfflineModel>
    {

    }

    public class BIRevenueOfflineModel : BITableModel
    {
        /// <summary>
        /// 金额总和
        /// </summary>
        public string payment_amount_sum_18001 { get; set; }
        public string park_name_dim { get; set; }
    }
}
