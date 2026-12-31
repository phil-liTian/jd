using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIIndicatorStatisticsRequest : BIRequest
    {
        public BIIndicatorStatisticsRequest()
        {
            APIKey = "IndicatorStatistics";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
        }
    }

    public class BIIndicatorStatisticsStableRequest : BIRequest
    {
        public BIIndicatorStatisticsStableRequest()
        {
            APIKey = "IndicatorStatisticsStable";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            //SelectedGroups.Add(new BISelectedGroupsModel()
            //{
            //    Code = "park_name",
            //    Type = "string"
            //});
        }
    }

    public class BIIndicatorStatisticsResponse : BIResponse<BIIndicatorStatisticsModel>
    { }
    public class BIIndicatorStatisticsStableResponse : BIResponse<BIIndicatorStatisticsModel>
    { }
    public class BIIndicatorStatisticsModel : BITableModel
    {
        /// <summary>
        /// 临停收入-缴纳停车费的实收金额的总和
        /// </summary>
        public string payment_amount_sum_18001 { get; set; }
        /// <summary>
        /// 停车场名称
        /// </summary>
        public string park_name_dim { get; set; }
    }
}
