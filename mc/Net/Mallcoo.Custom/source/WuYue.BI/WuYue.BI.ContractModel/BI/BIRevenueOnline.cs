using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIRevenueOnlineRequest : BIByMallRequest
    {
        public BIRevenueOnlineRequest()
        {
            APIKey = "RevenueOnline";
            FilterConditions[0].Conditions.Add(new BIConditionModel()
            {
                Code = "payment_type",
                Operator = "in",
                Values = new[] { "线上", "无感停车" }
            });
        }
    }

    public class BIRevenueOnlineResponse : BIResponse<BIRevenueOnlineModel>
    {

    }

    public class BIRevenueOnlineModel : BITableModel
    {
        /// <summary>
        /// 金额总和
        /// </summary>
        public string payment_amount_sum_18001 { get; set; }
        public string park_name_dim { get; set; }
    }
}
