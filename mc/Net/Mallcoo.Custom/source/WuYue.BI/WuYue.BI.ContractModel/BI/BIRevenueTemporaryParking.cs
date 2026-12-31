using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIRevenueTemporaryParkingDetailRequest : BIPageRequest
    {
        public BIRevenueTemporaryParkingDetailRequest()
        {
            APIKey = "RevenueTemporaryParkingDetail";
            //Action = "query/GetBookmarkTemplateResult";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }
    public class BIRevenueStableParkingDetailRequest : BIPageRequest
    {
        public BIRevenueStableParkingDetailRequest()
        {
            APIKey = "RevenueStableParkingDetail";
            //Action = "query/GetBookmarkTemplateResult";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }
    public class BIRevenueStableParkingDetailCountRequest : BIRequest
    {
        public BIRevenueStableParkingDetailCountRequest()
        {
            APIKey = "RevenueStableParkingDetailCount";
            //Action = "query/GetBookmarkTemplateResult";
            SelectedGroups = null;
            ConditionGroup = null;
        }
    }

    public class BIRevenueTemporaryParkingDetailResponse : BIResponse<BIRevenueTemporaryParkingDetailModel>
    { }


    public class BIRevenueTemporaryParkingDetailModel : BITableModel
    {
        public string time { get; set; }
        public string park_name_dim { get; set; }
        public string order_id_dim { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string park_plate_no_dim { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public string park_entry_time_dim { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public string park_leave_time_dim { get; set; }
        /// <summary>
        /// 支付大类 -- 渠道
        /// </summary>
        public string payment_type_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
        /// <summary>
        /// 券抵扣金额
        /// </summary>
        public string coupon_amount_dim { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public string bonus_amount_dim { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public string payment_amount_dim { get; set; }
        /// <summary>
        /// 订单总价
        /// </summary>
        public string order_total_price_dim { get; set; }
        /// <summary>
        /// 停留时长
        /// </summary>
        public string duration_dim { get; set; }

        /// <summary>
        /// 异常金额
        /// </summary>
        public string exception_amount_dim { get; set; }
    }

    public class BIRevenueStableParkingDetailResponse : BIResponse<BIRevenueStableParkingDetailModel>
    { }

    public class BIRevenueStableParkingDetailModel : BITableModel
    {
        public string time { get; set; }
        public string park_name_dim { get; set; }
        public string order_id_dim { get; set; }
        /// <summary>
        /// 订单类型
        /// </summary>
        public string order_type_dim { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string park_plate_no_dim { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public string park_entry_time_dim { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public string park_leave_time_dim { get; set; }
        /// <summary>
        /// 支付大类 -- 渠道
        /// </summary>
        public string payment_type_dim { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public string payment_method_dim { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public string payment_amount_dim { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public string order_total_price_dim { get; set; }
        /// <summary>
        /// 停留时长
        /// </summary>
        public string duration_dim { get; set; }
        /// <summary>
        /// 月租生效日期
        /// </summary>
        public string apply_time_dim { get; set; }
        /// <summary>
        /// 月租过期日期
        /// </summary>
        public string expire_time_dim { get; set; }
    }

    public class BIRevenueStableParkingDetailCountResponse : BIResponse<BIRevenueStableParkingDetailCountModel>
    { }

    public class BIRevenueStableParkingDetailCountModel : BITableModel
    {
        /// <summary>
        /// 总数
        /// </summary>
        public long totalcount { get; set; }
    }
}
