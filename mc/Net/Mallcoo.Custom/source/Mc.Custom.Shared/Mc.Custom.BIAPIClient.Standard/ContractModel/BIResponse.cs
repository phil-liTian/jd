using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class BIResponse
    {
        /// <summary>
        /// 状态，1为成功，其他为失败
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string msg { get; set; }
    }
    public class BIResponseData<TData>
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    /// <summary>
    /// 私有化BI
    /// </summary>
    public class SPLBIResponse
    {
        public int code { get; set; }
        public string message { get; set; }
        public string content { get; set; }
    }
    public class SPLBIResponse<T> : SPLBIResponse
    {
        public SPLBIResponseData<T> data { get; set; }
    }
    public class SPLBIAttributeResponse<T> : SPLBIResponse
    {
        public SPLBIAttributeResponseData<T> data { get; set; }
    }

    public class SPLBIResponseData<TData>
    {
        public BITable<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    public class SPLBIAttributeResponseData<TData>
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    /// <summary>
    /// 私有化BI
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class SPLBIAnalysisResponse<TData> : SPLBIResponse<TData>
    {

    }
    /// <summary>
    /// 私有化BI
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class SPLBIAnalysisAttributeResponse<TData> : SPLBIAttributeResponse<TData>
    {

    }
    public class SPLBIAnalysisSegmentResponse<TData> : SPLBIAttributeResponse<TData>
    {

    }

    #region BI1.0
    public class BIResponse<TData> : BIResponse
    {
        public BITable<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    public class BIEventResponse<TData> : BIResponse
    {
        public BITable<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }

    public class BITable<TData>
    {
        public Current<TData> current { get; set; }
    }

    public class Current<TData>
    {
        public List<TData> Result { get; set; }
    }

    public class BIColumnModel
    {
        public string code { get; set; }
        public string text { get; set; }
    }

    public class BIWebResponse<TData> : BIResponse
    {
        public BIWebTable<TData> biWebTable { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }
    public class BIWebTable<TData>
    {
        public BIWebTableCurrent<TData> current { get; set; }
    }

    public class BIWebTableCurrent<TData>
    {
        public List<TData> result { get; set; }
    }

    public class BIAttributeResponse<TData> : BIResponse
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }

    /// <summary>
    /// 分群分析
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class BISegmentResponse<TData> : BIResponse
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }

    /// <summary>
    /// 分群分析
    /// </summary>
    public class BISegmentResponse : BISegmentResponse<BISegmentResponseItemModel>
    {

    }

    public class BISegmentResponseItemModel
    {
        public long count { get; set; }
    }


    public class BIScatterResponse<TData> : BIResponse
    {
        public List<TData> table { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }

    public class BITableItemModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
    }

    public class GetConsumeRecordsResponse : BIResponse
    {
        public List<GetConsumeRecordItemModel> list { get; set; }
        public long totalCount { get; set; }
    }

    public class GetConsumeRecordItemModel
    {
        public long ProjectId { get; set; }
        public string ProjectName { get; set; }
        public long UserId { get; set; }
        public string UserCardId { get; set; }
        public string UserCardLevelName { get; set; }
        public string Mobile { get; set; }
        public string Name { get; set; }
        public long PlanId { get; set; }
        public string PlanName { get; set; }
        public List<string> PlanSelectedResources { get; set; }
        public double TotalAmount { get; set; }
        public List<GetConsumeRecordItemEventRecordItemModel> EventRecords { get; set; }
        public List<GetConsumeRecordItemCouponItemModel> Coupons { get; set; }
        public string LotteryChance { get; set; }
        public double Bonus { get; set; }
        public string CreateTime { get; set; }
        public string EventTime { get; set; }
        public string RealEventTime { get; set; }
        public string ID { get; set; }
    }

    public class GetConsumeRecordItemEventRecordItemModel
    {
        public string MallName { get; set; }
        public string EventDateWeek { get; set; }
        public string EventDateHour { get; set; }
        public string EventWeekDay { get; set; }
        public DateTime RealEventTime { get; set; }
        public DateTime EventTime { get; set; }
        public string ShopName { get; set; }
        public string CommercialTypeName { get; set; }
        public string SubcommercialTypeName { get; set; }
        public string BonusChannel { get; set; }
        public double PaymentAmount { get; set; }
        public string TradeID { get; set; }
        public string TradeSerialNo { get; set; }
        public string BusinessSource { get; set; }
        public string BusinessSourceData { get; set; }
    }

    public class GetConsumeRecordItemCouponItemModel
    {
        public long CouponId { get; set; }
        public string RuleNo { get; set; }
        public string Name { get; set; }
        public long SuccessCount { get; set; }
        public long FailureCount { get; set; }
        public long TotalCount { get; set; }
    }

    public class GetCouponDerivedResponse : BIResponse
    {
        public List<GetCouponDerivedTableModel> table { get; set; }
    }

    public class GetCouponDerivedTableModel
    {
        public long user_number { get; set; }
        public long count { get; set; }
        public string shop_shopname_dim { get; set; }
        public long measure { get; set; }
    }
    #endregion

    #region BI2.0
    public class BIResponseV2<TData> : BIResponse
    {
        public BITableV2<TData> data { get; set; }
    }
    public class BITableV2<TData>
    {
        public List<TData> rows { get; set; }
        public List<BIColumnModel> columns { get; set; }
    }

    //public class BIColumnModelV2 : BIColumnModel
    //{
    //    public string alias { get; set; }
    //    public string title { get; set; }
    //    public string fullAlias { get; set; }
    //}
    #endregion


    public interface IBaseBITableItem
    {
        string GetDayDim();
        DateTime GetDayDimDateTime();
    }
    public interface IBaseBITableItemWithTier
    {
        string GetTier();
    }
    public class BaseBITableItem : IBaseBITableItem
    {
        /// <summary>
        /// 分组时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// 分组时间-2.0
        /// </summary>
        public string eventtime_dim
        {
            get { return day_dim; }
            set { day_dim = value; }
        }
        /// <summary>
        /// 分组时间-2.0
        /// </summary>
        public string time_dim
        {
            get { return day_dim; }
            set { day_dim = value; }
        }

        public string GetDayDim()
        {
            return day_dim;
        }
        public DateTime GetDayDimDateTime()
        {
            if (DateTime.TryParse(GetDayDim(), out DateTime _dateTime))
            {
                return _dateTime;
            }
            return DateTime.MinValue;
        }
    }

    public class BaseBITableItemWithTier : BaseBITableItem, IBaseBITableItemWithTier
    {
        public string membership_tier_dim { get; set; }
        public string _membership_tier_dim
        {
            get { return membership_tier_dim; }
            set { membership_tier_dim = value; }
        }

        /// <summary>
        /// 属性卡级
        /// </summary>
        public string _membercard_dim
        {
            get { return membership_tier_dim; }
            set { membership_tier_dim = value; }
        }
        /// <summary>
        /// 事件卡级
        /// </summary>
        public string card_type_dim
        {
            get { return membership_tier_dim; }
            set { membership_tier_dim = value; }
        }
        public string GetTier()
        {
            return membership_tier_dim;
        }
    }
}
