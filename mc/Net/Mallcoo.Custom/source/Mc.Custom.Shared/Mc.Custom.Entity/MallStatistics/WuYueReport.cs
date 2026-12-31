using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MallStatistics
{
    [BsonIgnoreExtraElements]
    public class WuYueReport : IAutoIncr<string>
    {
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场编号
        /// </summary>
        public string MallID { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string ProjectID { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string AreaName { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime  DAY { get; set; }
         /// <summary>
        /// 本年新增会员
        /// </summary>
        public int? YearMember { get; set; }
        /// <summary>
        /// 本月新增会员
        /// </summary>
        public int? Member { get; set; }
        /// <summary>
        /// 会员总数
        /// </summary>
        public int? MemberAcc { get; set; }
        /// <summary>
        /// 本月活跃会员数
        /// </summary>
        public int? ActiveMember { get; set; }
        /// <summary>
        /// 本月会员消费金额
        /// </summary>
        public double? ConsumeAmount { get; set; }
        /// <summary>
        /// 本月会员消费金额(包含超市)
        /// </summary>
        public double? ConsumeAmountAll { get; set; }
        /// <summary>
        /// 本月会员消费人数
        /// </summary>
        public int? ConsumeCount { get; set; }
        /// <summary>
        /// 本月会员消费次数
        /// </summary>
        public int? ConsumeNum { get; set; }
        /// <summary>
        /// 上周新增会员
        /// </summary>
        public int? WeekMember { get; set; }
        /// <summary>
        /// 客单价
        /// </summary>
        public double? ConsPrice { get; set; }
        /// <summary>
        /// 笔单价
        /// </summary>
        public double? AvgPrice { get; set; }
        /// <summary>
        /// 上一年活跃会员
        /// </summary>
        public int? LastYearActiveMember { get; set; }
        /// <summary>
        /// 购买率
        /// </summary>
        public double? PhurchaseRate { get; set; }
        /// <summary>
        /// 区分月度日度
        /// </summary>
        public Int32 Status { get; set; }

        /// <summary>
        /// 非当月销售退货金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 本月考核消费金额(本月考核消费金额 = 本月消费金额-非当月销售退货金额)
        /// </summary>
        public double CheckAmountAll { get; set; }
        /// <summary>
        /// 本月考核消费金额(不含超市)
        /// </summary>
        public double CheckAmount { get; set; }

    }
}
