using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 太古里会员报表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGLConsumeMemberReport : LIDEntity
    {
        /// <summary>
        /// 日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Date { get; set; }
        /// <summary>
        /// 年
        /// </summary>
        [BsonIgnore]
        public int Year
        {
            get
            {
                return Date.Year;
            }
        }

        /// <summary>
        /// 月
        /// </summary>
        [BsonIgnore]
        public int Month
        {
            get
            {
                return Date.Month;
            }
        }

        /// <summary>
        /// 各卡级数据
        /// </summary>
        public Dictionary<string, TGLConsumeMemberReportCardLevelItem> Datas { get; set; }
        /// <summary>
        /// 非0消费会员数 - 合计
        /// </summary>
        [BsonIgnore]
        public int ConsumeMemberTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.ConsumeMember);
            }
        }
        /// <summary>
        /// 当月新增 - 合计
        /// </summary>
        [BsonIgnore]
        public int IncreasedTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.Increased);
            }
        }
        /// <summary>
        /// 当年新增 - 合计
        /// </summary>
        [BsonIgnore]
        public int YearIncreasedTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.YearIncreased);
            }
        }

        /// <summary>
        /// 当月CRM销售 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal CRMConsumeAmountTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.CRMConsumeAmount);
            }
        }
        /// <summary>
        /// 当年CRM累计销售 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal YearCRMConsumeAmountTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.YearCRMConsumeAmount);
            }
        }

        /// <summary>
        /// 南区当月CRM销售 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal SouthCRMConsumeAmountTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.SouthCRMConsumeAmount);
            }
        }
        /// <summary>
        /// 南区当年CRM累计销售 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal YearSouthCRMConsumeAmountTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.SouthYearCRMConsumeAmount);
            }
        }
        /// <summary>
        /// 北区当月CRM销售 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal NorthCRMConsumeAmountTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.NorthCRMConsumeAmount);
            }
        }
        /// <summary>
        /// 北区当年CRM累计销售 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal YearNorthCRMConsumeAmountTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.NorthYearCRMConsumeAmount);
            }
        }
        /// <summary>
        /// 当月活跃会员 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal ActiveTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.Active);
            }
        }
        /// <summary>
        /// 当年活跃会员 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal YearActiveTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.YearActive);
            }
        }
        /// <summary>
        /// 当月新增非0消费会员 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal NewMemberTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.NewMember);
            }
        }

        /// <summary>
        /// 当年累计新增非0消费会员 - 合计
        /// </summary>
        [BsonIgnore]
        public decimal YearNewMemberTotal
        {
            get
            {
                if (Datas == null)
                {
                    return 0;
                }
                return Datas.Sum(o => o.Value.YearNewMember);
            }
        }


    }
    /// <summary>
    /// 太古里会员报表-各卡级数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGLConsumeMemberReportCardLevelItem
    {
        /// <summary>
        /// 日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Date { get; set; }
        /// <summary>
        /// 卡级别
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 卡代号
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 非0消费会员数
        /// </summary>
        public int ConsumeMember { get; set; }
        /// <summary>
        /// 当年累计非0消费会员数
        /// </summary>
        public int YearConsumeMember { get; set; }
        /// <summary>
        /// 当月新增
        /// </summary>
        public int Increased { get; set; }
        /// <summary>
        /// 当年累计新增
        /// </summary>
        public int YearIncreased { get; set; }
        /// <summary>
        /// 当月CRM销售
        /// </summary>
        public decimal CRMConsumeAmount { get; set; }
        /// <summary>
        /// 当年CRM累计销售
        /// </summary>
        public decimal YearCRMConsumeAmount { get; set; }

        #region 南区
        /// <summary>
        /// 南区当月CRM销售
        /// </summary>
        public decimal SouthCRMConsumeAmount { get; set; }
        /// <summary>
        /// 南区当年CRM累计销售
        /// </summary>
        public decimal SouthYearCRMConsumeAmount { get; set; }
        #endregion

        #region 北区
        /// <summary>
        /// 北区当月CRM销售
        /// </summary>
        public decimal NorthCRMConsumeAmount { get; set; }
        /// <summary>
        /// 北区当年CRM累计销售
        /// </summary>
        public decimal NorthYearCRMConsumeAmount { get; set; }
        #endregion

        /// <summary>
        /// 升级人数
        /// </summary>
        [BsonIgnore]
        public int GradeUp
        {
            get
            {
                return ConsumeMember - NewMember;
            }
        }
        /// <summary>
        /// 当月新注册非0消费会员
        /// </summary>
        public int NewMember { get; set; }
        /// <summary>
        /// 当年累计新注册非0消费会员
        /// </summary>
        public int YearNewMember { get; set; }
        /// <summary>
        /// 当月活跃会员
        /// </summary>
        public int Active { get; set; }
        /// <summary>
        /// 本年活跃会员
        /// </summary>
        public int YearActive { get; set; }
    }
}
