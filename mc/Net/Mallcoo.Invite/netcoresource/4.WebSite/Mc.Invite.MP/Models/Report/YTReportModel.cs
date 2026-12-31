using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Models.Report
{

    public class YTBaseReportModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 类型 1：日，2：周，3：月，4：累计
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 类型名
        /// </summary>
        public string TypeName
        {
            get
            {
                switch (Type)
                {
                    case 1: return "日";
                    case 2: return "周";
                    case 3: return "月";
                    case 4: return "累计";
                    default: return "";
                }
            }
        }
        /// <summary>
        /// 云泰项目编号
        /// </summary>
        public string Store_No { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }
    }
    public class YTActivityReportModel : YTBaseReportModel
    {
        /// <summary>
        /// 活动总数
        /// </summary>
        public int Total { get; set; }
        public int SP { get; set; }
        public int PR { get; set; }
    }


    public class YTPrivilegeReportModel : YTBaseReportModel
    {
        /// <summary>
        /// 会员类型 1:普通，2:Plus
        /// </summary>
        public int VIPType { get; set; }
        public string VIPTypeName
        {
            get
            {
                switch (VIPType)
                {
                    case 1: return "普通会员";
                    case 2: return "PLUS会员";
                    default: return "";
                }
            }
        }
        /// <summary>
        /// 活动总数
        /// </summary>
        public int Count { get; set; }
    }

    public class YTShopReportModel : YTBaseReportModel
    {
        /// <summary>
        /// 优惠商户数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 总商户数
        /// </summary>
        public int Count_Total { get; set; }
    }

    public class YTOperationReportModel : YTBaseReportModel
    {
        public bool IsPlus { get; set; } = false;
        /// <summary>
        /// 会员类型
        /// </summary>
        public int VIPType { get; set; }
        public string VIPTypeName
        {
            get
            {
                switch (VIPType)
                {
                    case 1: return "普通会员";
                    case 2: return "PLUS会员";
                    default: return "";
                }
            }
        }

        /// <summary>
        /// 会员累计数量
        /// </summary>
        public int VIP_TOTAL { get; set; }
        /// <summary>
        /// 会员新增
        /// </summary>
        public int VIP_ADD { get; set; }
        /// <summary>
        /// 会员新增指标
        /// </summary>
        public int VIP_ADD_TARGET { get; set; }
        /// <summary>
        /// 活跃会员数
        /// </summary>
        public int VIP_ACTIVE { get; set; }
        /// <summary>
        /// 客单价
        /// </summary>
        public double MemberPrice { get; set; }
        /// <summary>
        /// 会员消费笔数
        /// </summary>
        public long COUNT_VIP { get; set; }
        /// <summary>
        /// 总消费笔数
        /// </summary>
        public long COUNT_TOTAL { get; set; }
        /// <summary>
        /// 会员消费额
        /// </summary>
        public double AMOUNT_VIP { get; set; }
        /// <summary>
        /// 总消费额
        /// </summary>
        public double AMOUNT_TOTAL { get; set; }
        /// <summary>
        /// 消费会员数
        /// </summary>
        public long AMOUNT_VIP_COUNT { get; set; }

    }
}