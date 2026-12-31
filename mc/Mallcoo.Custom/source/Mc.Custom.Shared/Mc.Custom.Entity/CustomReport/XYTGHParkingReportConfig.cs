using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CustomReport
{
    //[BsonIgnoreExtraElements]
    //public class XYTGHParkingReportConfig_old : LBaseMPEntity
    //{

    //}
    /// <summary>
    /// 兴业太古汇定制车场报表配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XYTGHParkingReportConfig : LBaseMPEntity
    {
        /// <summary>
        /// 开始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartDate { get; set; }
        /// <summary>
        /// 结束日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndDate { get; set; }
        /// <summary>
        /// 报表配置
        /// </summary>
        public List<XYTGHParkingReportConfigItem> ConfigItems { get; set; }
    }
    /// <summary>
    /// 兴业太古汇定制车场报表配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XYTGHParkingReportConfigItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 优先级，越大越靠前
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 是否使用权益
        /// </summary>
        public bool IsMallRight { get; set; }
        /// <summary>
        /// 权益列表
        /// </summary>
        public List<XYTGHParkingReportConfig_MallRight> MallRights { get; set; }
        /// <summary>
        /// 是否使用券
        /// </summary>
        public bool IsUseCoupon { get; set; }
        /// <summary>
        /// 券规则集合
        /// </summary>
        public List<XYTGHParkingReportConfig_CouponRule> CouponRules { get; set; }
    }

    /// <summary>
    /// 权益
    /// </summary>
    public class XYTGHParkingReportConfig_MallRight
    {
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否使用权益别名
        /// </summary>
        public bool IsUseAlias { get; set; }
        /// <summary>
        /// 权益别名
        /// </summary>
        public string Alias { get; set; }
    }
    /// <summary>
    /// 券规则
    /// </summary>
    public class XYTGHParkingReportConfig_CouponRule
    {
        /// <summary>
        /// 券名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string RuleNo { get; set; }
    }
}
