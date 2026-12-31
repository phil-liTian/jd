using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    #region 旧报表
    public class XCBuyTuanCountBIResponse : BIWebResponse<XCBuyTuanCountTableCurrentResultModel>
    {
    }

    public class XCBuyTuanCountTableCurrentResultModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long groupon_id_dim { get; set; }
        /// <summary>
        /// 团购名称（扩展）
        /// </summary>
        public string tuanname_dim { get; set; }
        /// <summary>
        /// 购买团购人数
        /// </summary>
        public long? distinct_totalcount_20001 { get; set; }
        /// <summary>
        /// 购买团购人数 - 环比值
        /// </summary>
        public long? distinct_totalcount_20001_value { get; set; }
        /// <summary>
        /// 购买团购的数量总和
        /// </summary>
        public long? order_product_amount_sum_20001 { get; set; }
        /// <summary>
        /// 购买团购的数量总和 - 环比值
        /// </summary>
        public long? order_product_amount_sum_20001_value { get; set; }
    }

    public class XCActivityJoinCountBIResponse : BIWebResponse<XCActivityJoinCountTableCurrentResultModel>
    {

    }
    public class XCActivityJoinCountTableCurrentResultModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long activity_id_dim { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string activity_name_dim { get; set; }
        /// <summary>
        /// 报名活动的总人数
        /// </summary>
        public long? distinct_totalcount_15003 { get; set; }
        /// <summary>
        /// 报名活动的总人数 - 环比值
        /// </summary>
        public long? distinct_totalcount_15003_value { get; set; }
        /// <summary>
        /// 报名活动的总次数
        /// </summary>
        public long? totalcount_15003 { get; set; }
        /// <summary>
        /// 报名活动的总次数 - 环比值
        /// </summary>
        public long? totalcount_15003_value { get; set; }
    }

    public class XCPromotionCouponCountBIResponse : BIWebResponse<XCPromotionCouponCountTableCurrentResultModel>
    {

    }
    public class XCPromotionCouponCountTableCurrentResultModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long coupon_id_dim { get; set; }
        /// <summary>
        /// 卡券名称（扩展）
        /// </summary>
        public string coupon_name_extend_dim { get; set; }
        /// <summary>
        /// 领取券的总人数
        /// </summary>
        public long? distinct_totalcount_21001 { get; set; }
        /// <summary>
        /// 领取券的总人数 - 环比值
        /// </summary>
        public long? distinct_totalcount_21001_value { get; set; }
        /// <summary>
        /// 领取券的总次数
        /// </summary>
        public long? totalcount_21001 { get; set; }
        /// <summary>
        /// 领取券的总次数 - 环比值
        /// </summary>
        public long? totalcount_21001_value { get; set; }
    }

    public class XCNewMemberBIResponse : BIResponse<XCNewMemberTableCurrentResultModel>
    {

    }
    public class XCNewMemberTableCurrentResultModel
    {
        public long mallid_dim { get; set; }
        public string mallname_dim { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// 开绑卡总人数
        /// </summary>
        public long distinct_totalcount_25003 { get; set; }
    }

    public class XCTotalMemberBIResponse : BIResponse<XCTotalMemberTableCurrentResultModel>
    {

    }
    public class XCTotalMemberTableCurrentResultModel
    {
        public long mallid_dim { get; set; }
        public string mallname_dim { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// 开绑卡总人数
        /// </summary>
        public long distinct_totalcount_25003 { get; set; }
    }

    public class XCActiveMemberBIResponse : BIResponse<XCActiveMemberTableCurrentResultModel>
    {

    }
    public class XCActiveMemberTableCurrentResultModel
    {
        public long mallid_dim { get; set; }
        public string mallname_dim { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// 打开应用页面的总人数
        /// </summary>
        public long distinct_totalcount_13001 { get; set; }
    }

    public class XCMemberConsumeBIResponse : BIResponse<XCMemberConsumeTableCurrentResultModel>
    {

    }
    public class XCMemberConsumeTableCurrentResultModel
    {
        public long mallid_dim { get; set; }
        public string mallname_dim { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public long? distinct_totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总次数
        /// </summary>
        public long? totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的实收金额的总和
        /// </summary>
        public double? payment_amount_sum_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的会员笔单价
        /// </summary>
        public double? custommeasure50_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的实收金额的人均值
        /// </summary>
        public double? payment_amount_uniqeavg_25001 { get; set; }
    }

    public class XCIMSBIResponse : BIResponse<XCIMSTableCurrentResultModel>
    {

    }
    public class XCIMSTableCurrentResultModel
    {
        public string mallname_dim { get; set; }
        /// <summary>
        /// 计划名称
        /// </summary>
        public string plan_name_dim { get; set; }
        /// <summary>
        /// 发放权益类型
        /// </summary>
        public string plan_benefit_dim { get; set; }
        /// <summary>
        /// 营销计划触达的总人数
        /// </summary>
        public long distinct_totalcount_27001 { get; set; }
    }

    #endregion
}
