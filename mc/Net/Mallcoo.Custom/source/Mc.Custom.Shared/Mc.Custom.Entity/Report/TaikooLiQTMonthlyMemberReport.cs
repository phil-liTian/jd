using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Report
{
    /// <summary>
    /// 太古里月度会员报表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TaikooLiQTMonthlyMemberReport : LIDEntity
    {
        public TaikooLiQTMonthlyMemberReport()
        {
            Reports = new List<TaikooLiQTMonthlyMemberReportItemModel>();
            ReportDic = new Dictionary<string, TaikooLiQTMonthlyMemberReportItemModel>();
        }
        /// <summary>
        /// 数据处理
        /// </summary>
        public void InitData()
        {
            ReportDic = Reports.ToDictionary(o => o.CardTitle);
            if (Reports != null)
            {
                Total_No_of_Members_a = Reports.Sum(o => o.Total_No_of_Members_a);
            }

            if (Active_Spenders_Trade_Participation != null)
            {
                Active_Spenders_Trade_Participation_Dic = Active_Spenders_Trade_Participation.ToDictionary(o => o.Name, o => o.Value);
            }
            if (Non_Active_Spenders_Trade_Participation != null)
            {
                Non_Active_Spenders_Trade_Participation_Dic = Non_Active_Spenders_Trade_Participation.ToDictionary(o => o.Name, o => o.Value);
            }
            if (Top_25_Spenders_Trade_Participation != null)
            {
                Top_25_Spenders_Trade_Participation_Dic = Top_25_Spenders_Trade_Participation.ToDictionary(o => o.Name, o => o.Value);
            }
            //var properties = this.GetType().GetProperties();
            Active_Spenders_Time_of_Visit = Active_Spenders_Time_of_Visit_Weekday + Active_Spenders_Time_of_Visit_Weekend;
            Non_Active_Spenders_Time_of_Visit = Non_Active_Spenders_Time_of_Visit_Weekday + Non_Active_Spenders_Time_of_Visit_Weekend;
            Top_25_Spenders_Time_of_Visit = Top_25_Spenders_Time_of_Visit_Weekday + Top_25_Spenders_Time_of_Visit_Weekend;
            if (Active_Spenders_Trade_Participation != null)
            {
                Active_Spenders_Trade_Participation_Total = Active_Spenders_Trade_Participation.Sum(o => o.Value);
            }
            if (Non_Active_Spenders_Trade_Participation != null)
            {
                Non_Active_Spenders_Trade_Participation_Total = Non_Active_Spenders_Trade_Participation.Sum(o => o.Value);
            }
            if (Top_25_Spenders_Trade_Participation != null)
            {
                Top_25_Spenders_Trade_Participation_Total = Top_25_Spenders_Trade_Participation.Sum(o => o.Value);
            }
        }

        //private object SUM(IEnumerable<System.Reflection.PropertyInfo> properties, string nameStartWith, string tagName)
        //{
        //    var pros = properties.Where(o => o.Name.StartsWith(nameStartWith));
        //    var tagPro = properties.First(o => o.Name == tagName);
        //    object t = tagPro.GetValue();
        //    foreach (var pro in pros)
        //    {
        //        var v = pro.GetValue(this);
        //        t = SUM(t, v);
        //    }
        //    return t;
        //}

        /// <summary>
        /// 相加
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private object SUM(object a, object b)
        {
            if (a == null)
            {
                return b;
            }
            if (b == null)
            {
                return a;
            }
            var at = a.GetType();
            if (at != b.GetType())
            {
                throw new NotSupportedException("不支持异类型相加");
            }
            switch (at.Name)
            {
                case "Int16":
                    return (short)a + (short)b;
                case "Int32":
                    return (int)a + (int)b;
                case "Int64":
                    return (long)a + (long)b;
                case "Float":
                    return (float)a + (float)b;
                case "Double":
                    return (double)a + (double)b;
                case "Decimal":
                    return (decimal)a + (decimal)b;
                default:
                    throw new NotSupportedException("不支持的类型");
            }
        }

        /// <summary>
        /// 报表年份
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 报表月份
        /// </summary>
        public int Month { get; set; }
        /// <summary>
        /// 报表创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 报表更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 会员本月销售总额，数字从积分来。税前 
        /// </summary>
        public decimal Total_CRM_Captured_Sales { get; set; }
        /// <summary>
        /// 本年累积会员销售总额，数字从积分来。税前 
        /// </summary>
        public decimal Total_CRM_Captured_Sales_YTD { get; set; }
        /// <summary>
        /// 项目本月销售总额。税前
        /// </summary>
        public decimal Total_Mall_Sales { get; set; }
        /// <summary>
        /// 本年累积项目销售总额。税前
        /// </summary>
        public decimal Total_Mall_Sales_YTD { get; set; }
        /// <summary>
        /// 自会员系统上线以来，消费超过1M的会员总数
        /// </summary>
        public int Total_No_of_1m_Members { get; set; }
        /// <summary>
        /// 消费超过1M的会员本月的消费金额
        /// </summary>
        public decimal Total_Spending_of_1m_Members { get; set; }

        public decimal Sample_Size_Active { get; set; }
        public decimal Sample_Size_No_Active { get; set; }
        public decimal Sample_Size_Top_25 { get; set; }
        public decimal Active_Spenders_M { get; set; }
        public decimal Active_Spenders_F { get; set; }
        public decimal Active_Spenders_N { get; set; }
        public decimal Non_Active_Spenders_M { get; set; }
        public decimal Non_Active_Spenders_F { get; set; }
        public decimal Non_Active_Spenders_N { get; set; }
        public decimal Top_25_Spenders_M { get; set; }
        public decimal Top_25_Spenders_F { get; set; }
        public decimal Top_25_Spenders_N { get; set; }

        [BsonIgnore]
        public int Total_No_of_Members_a { get; private set; }

        [BsonIgnore]
        public decimal Active_Spenders_Time_of_Visit { get; private set; }
        [BsonIgnore]
        public decimal Non_Active_Spenders_Time_of_Visit { get; private set; }
        [BsonIgnore]
        public decimal Top_25_Spenders_Time_of_Visit { get; private set; }

        public decimal Active_Spenders_Time_of_Visit_Weekday { get; set; }
        public decimal Active_Spenders_Time_of_Visit_Weekend { get; set; }
        public decimal Non_Active_Spenders_Time_of_Visit_Weekday { get; set; }
        public decimal Non_Active_Spenders_Time_of_Visit_Weekend { get; set; }
        public decimal Top_25_Spenders_Time_of_Visit_Weekday { get; set; }
        public decimal Top_25_Spenders_Time_of_Visit_Weekend { get; set; }

        [BsonIgnore]
        public decimal Active_Spenders_Trade_Participation_Total { get; private set; }
        [BsonIgnore]
        public decimal Non_Active_Spenders_Trade_Participation_Total { get; private set; }
        [BsonIgnore]
        public decimal Top_25_Spenders_Trade_Participation_Total { get; private set; }

        public List<TaikooLiQTMonthlyMemberReportTradeParticipationItem> Active_Spenders_Trade_Participation { get; set; }

        public List<TaikooLiQTMonthlyMemberReportTradeParticipationItem> Non_Active_Spenders_Trade_Participation { get; set; }

        public List<TaikooLiQTMonthlyMemberReportTradeParticipationItem> Top_25_Spenders_Trade_Participation { get; set; }

        [BsonIgnore]
        public Dictionary<string, decimal> Active_Spenders_Trade_Participation_Dic { get; private set; }
        [BsonIgnore]
        public Dictionary<string, decimal> Non_Active_Spenders_Trade_Participation_Dic { get; private set; }
        [BsonIgnore]
        public Dictionary<string, decimal> Top_25_Spenders_Trade_Participation_Dic { get; private set; }

        //public decimal Active_Spenders_Trade_Participation_F_And_B { get; set; }
        //public decimal Active_Spenders_Trade_Participation_Fashion_Costume_Accessories { get; set; }
        //public decimal Active_Spenders_Trade_Participation_Jewelry_And_Watch { get; set; }
        //public decimal Active_Spenders_Trade_Participation_Anchor { get; set; }
        //public decimal Active_Spenders_Trade_Participation_Beauty_Makeup { get; set; }
        //public decimal Active_Spenders_Trade_Participation_Service { get; set; }
        //public decimal Active_Spenders_Trade_Participation_Lifestyle { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_F_And_B { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_Fashion_Costume_Accessories { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_Jewelry_And_Watch { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_Anchor { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_Beauty_Makeup { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_Service { get; set; }
        //public decimal Non_Active_Spenders_Trade_Participation_Lifestyle { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_F_And_B { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_Fashion_Costume_Accessories { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_Jewelry_And_Watch { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_Anchor { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_Beauty_Makeup { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_Service { get; set; }
        //public decimal Top_25_Spenders_Trade_Participation_Lifestyle { get; set; }

        public decimal Active_Spenders_Frequency_of_Visit_Once { get; set; }
        public decimal Active_Spenders_Frequency_of_Visit_Twice { get; set; }
        public decimal Active_Spenders_Frequency_of_Visit_3_5_Times { get; set; }
        public decimal Active_Spenders_Frequency_of_Visit_6_Times_Or_More { get; set; }
        public decimal Non_Active_Spenders_Frequency_of_Visit_Once { get; set; }
        public decimal Non_Active_Spenders_Frequency_of_Visit_Twice { get; set; }
        public decimal Non_Active_Spenders_Frequency_of_Visit_3_5_Times { get; set; }
        public decimal Non_Active_Spenders_Frequency_of_Visit_6_Times_Or_More { get; set; }
        public decimal Top_25_Spenders_Frequency_of_Visit_Once { get; set; }
        public decimal Top_25_Spenders_Frequency_of_Visit_Twice { get; set; }
        public decimal Top_25_Spenders_Frequency_of_Visit_3_5_Times { get; set; }
        public decimal Top_25_Spenders_Frequency_of_Visit_6_Times_Or_More { get; set; }


        /// <summary>
        /// 各卡级报表信息
        /// </summary>
        public List<TaikooLiQTMonthlyMemberReportItemModel> Reports { get; set; }
        /// <summary>
        /// 各卡级报表信息
        /// </summary>
        [BsonIgnore]
        public Dictionary<string, TaikooLiQTMonthlyMemberReportItemModel> ReportDic { get; private set; }

    }
    /// <summary>
    /// 太古里月度会员报表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TaikooLiQTMonthlyMemberReportItemModel
    {
        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 会员卡等级名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public int CardLevel { get; set; }
        public int Total_No_of_Members_a { get; set; }
        public int Total_No_of_Members_With_Lifetime_Spending_b { get; set; }
        public int Total_No_of_Members_With_Spending_In_Reporting_Month_c { get; set; }
        public int Total_No_of_New_Members_d { get; set; }
        public int Total_No_of_Members_With_Spending_In_Past_3_Months_S3 { get; set; }
        public int Total_No_of_Members_With_Spending_In_Past_6_Months_S6 { get; set; }
        public int Total_No_of_Member_Upgrade { get; set; }
        /// <summary>
        /// 本月各等级会员销售
        /// </summary>
        public decimal Total_Spending_By_Tier { get; set; }
        /// <summary>
        /// 本年各等级会员销售
        /// </summary>
        public decimal Total_Spending_By_Tier_YTD { get; set; }

        public int Total_No_of_Members_With_Points_Earned { get; set; }
        public int Total_No_of_Members_With_Points_Burned { get; set; }

        /// <summary>
        /// 会员本月销售总额，数字从积分来。税前 
        /// </summary>
        public decimal Total_CRM_Captured_Sales { get; set; }
        /// <summary>
        /// 本年累积会员销售总额，数字从积分来。税前 
        /// </summary>
        public decimal Total_CRM_Captured_Sales_YTD { get; set; }

    }

    /// <summary>
    /// 业态数据
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TaikooLiQTMonthlyMemberReportTradeParticipationItem : TaikooLiQTMonthlyMemberReportBaseListItem
    {
        public string Code { get; set; }
        //public string Name { get; set; }
        //public decimal Value { get; set; }
    }

    /// <summary>
    /// 业态数据
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TaikooLiQTMonthlyMemberReportBaseListItem
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
    }
}
