using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIReportTemporaryDiscountRequest : BIRequest
    {
        public BIReportTemporaryDiscountRequest()
        {
            APIKey = "ReportTemporaryDiscount";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "discount_name",
                Type = "string"
            });
        }
    }


    public class BIReportTemporaryDiscountResponse : BIResponse<BIReportTemporaryDiscountModel> { }

    public class BIReportTemporaryDiscountModel : BITableModel
    {
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string discount_name_dim { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double? total_free_amount_sum_18009 { get; set; }
        /// <summary>
        /// 优惠时长
        /// </summary>
        public double? duration_sum_18009 { get; set; }
    }
}
