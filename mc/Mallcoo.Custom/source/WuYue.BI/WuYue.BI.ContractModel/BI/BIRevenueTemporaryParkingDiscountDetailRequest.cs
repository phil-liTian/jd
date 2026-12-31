using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIRevenueTemporaryParkingDiscountDetailRequest : BIPageRequest
    {
        public BIRevenueTemporaryParkingDiscountDetailRequest()
        {
            APIKey = "RevenueTemporaryParkingDiscountDetail";
            //Action = "query/GetBookmarkTemplateResult";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }
    public class BIRevenueTemporaryParkingDiscountDetailResponse : BIResponse<BIRevenueStableParkingDiscountDetailModel>
    { }

    public class BIRevenueStableParkingDiscountDetailModel : BITableModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        public string discount_name_dim { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string remark_dim { get; set; }
        /// <summary>
        /// 总计优惠
        /// </summary>
        public double? total_free_amount_dim { get; set; }
        /// <summary>
        /// 停留时长
        /// </summary>
        public double? duration_dim { get; set; }
    }
}
