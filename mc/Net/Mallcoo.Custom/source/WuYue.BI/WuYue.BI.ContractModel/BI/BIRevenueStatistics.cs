using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    /// <summary>
    /// BI营收统计
    /// </summary>
    public class BIRevenueStatisticsRequest : BIByMallRequest
    {
        public BIRevenueStatisticsRequest()
        {
            APIKey = "RevenueStatistics";
        }
    }
    /// <summary>
    /// BI营收统计
    /// </summary>
    public class BIRevenueStatisticsStableRequest : BIByMallRequest
    {
        public BIRevenueStatisticsStableRequest()
        {
            APIKey = "RevenueStatisticsStable";
        }
    }
    /// <summary>
    /// BI营收统计
    /// </summary>
    public class BIRevenueStatisticsResponse : BIResponse<BIRevenueStatisticsModel>
    {

    }

    /// <summary>
    /// BI营收统计
    /// </summary>
    public class BIRevenueStatisticsStableResponse : BIResponse<BIRevenueStatisticsModel>
    {

    }
    /// <summary>
    /// BI营收统计
    /// </summary>
    public class BIRevenueStatisticsModel : BITableModel
    {
        public string payment_amount_sum_18001 { get; set; }
        public string park_name_dim { get; set; }
    }
}
