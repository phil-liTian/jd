using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient.ContractModel
{
    public class YTMemberTotalRequest : BIRequest
    {
        public YTMemberTotalRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTMemberTotalResponse : BIEventResponse<YTMemberTotalItemModel>
    {

    }
    public class YTMemberTotalItemModel
    {
        /// <summary>
        /// 开卡商场
        /// </summary>
        public string _card_source_dim { get; set; }
        /// <summary>
        /// 用户数
        /// </summary>
        public int distinct_totalcount_25013 { get; set; }
    }

    public class YTPlusMemberTotalRequest : BIRequest
    {
        public YTPlusMemberTotalRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTPlusMemberTotalResponse : BIEventResponse<YTPlusMemberTotalItemModel>
    {

    }
    public class YTPlusMemberTotalItemModel
    {
        /// <summary>
        /// 开卡商场
        /// </summary>
        public string _member_plus_extend_mall_name_dim { get; set; }
        /// <summary>
        /// 开绑卡总人数
        /// </summary>
        public int distinct_totalcount_25008 { get; set; }
    }

    public class YTMemberNewRequest : BIRequest
    {
        public YTMemberNewRequest()
        {
            SelectedGroups = null;
        }
    }

    public class YTMemberNewResponse : BIResponse<YTMemberNewItemModel>
    { }
    public class YTMemberNewItemModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 首次开卡商场
        /// </summary>
        public string _card_source_dim { get; set; }
        /// <summary>
        /// 开绑卡总人数
        /// </summary>
        public int distinct_totalcount_25013 { get; set; }
    }

    public class YTPlusMemberNewRequest : BIRequest
    {
        public YTPlusMemberNewRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTPlusMemberNewResponse : BIResponse<YTPlusMemberNewItemModel>
    { }
    public class YTPlusMemberNewItemModel
    {
        /// <summary>
        /// 付费会员注册日期（扩展）
        /// </summary>
        public DateTime _member_plus_extend_first_time_dim { get; set; }
        /// <summary>
        /// 付费会员购买商场（扩展）
        /// </summary>
        public string _member_plus_extend_mall_name_dim { get; set; }
        /// <summary>
        /// 购买付费会员的总人数
        /// </summary>
        public int distinct_totalcount_25008 { get; set; }
    }

    public class YTActiveMemberRequest : BIRequest
    {
        public YTActiveMemberRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTActiveMemberResponse : BIResponse<YTActiveMemberItemModel>
    { }
    public class YTActiveMemberItemModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 打开应用页面的总人数
        /// </summary>
        public int distinct_totalcount_13001 { get; set; }
    }

    public class YTActivePlusMemberRequest : BIRequest
    {
        public YTActivePlusMemberRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTActivePlusMemberResponse : BIResponse<YTActivePlusMemberItemModel>
    { }
    public class YTActivePlusMemberItemModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 打开应用页面的总人数
        /// </summary>
        public int distinct_totalcount_13001 { get; set; }
    }

    public class YTMemberConsumeRequest : BIRequest
    {
        public YTMemberConsumeRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTMemberConsumeResponse : BIResponse<YTMemberConsumeItemModel>
    { }
    public class YTMemberConsumeItemModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public int distinct_totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总次数
        /// </summary>
        public long totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价
        /// </summary>
        public double custommeasure51_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的实收金额的总和
        /// </summary>
        public double payment_amount_sum_25001 { get; set; }
    }


    public class YTPlusMemberConsumeRequest : BIRequest
    {
        public YTPlusMemberConsumeRequest()
        {
            SelectedGroups = null;
        }
    }
    public class YTPlusMemberConsumeResponse : BIResponse<YTPlusMemberConsumeItemModel>
    { }
    public class YTPlusMemberConsumeItemModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime day_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// CRM会员消费的总人数
        /// </summary>
        public int distinct_totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的总次数
        /// </summary>
        public long totalcount_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的会员客单价
        /// </summary>
        public double custommeasure51_25001 { get; set; }
        /// <summary>
        /// CRM会员消费的实收金额的总和
        /// </summary>
        public double payment_amount_sum_25001 { get; set; }
    }
}
