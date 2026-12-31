using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 秒杀活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Seckill : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 活动分类
        /// </summary>
        public SeckillClassify Classify { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public SeckillType ActivityType { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActivityDate { get; set; }

        /// <summary>
        /// 活动时段
        /// </summary>
        public SeckillPeriod Period { get; set; }

        /// <summary>
        /// 活动开始时间(等于活动日期加活动时段开始时间，冗余字段方便查询)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间(=活动日期加活动时段结束时间，冗余字段方便查询)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 参与秒杀活动的商品SKU，SKU数据主要来自ProductSpec表，销售价来自ProductSpecExpenses表
        /// </summary>
        public List<SeckillProductSpec> Items { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 可用时段 1 周一 2 周二 3 周三 以此类推
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 审核状态（仅商户）
        /// </summary>
        public AuditStatusEnum AuditStatus { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 库存释放类型 0 不处理  1 到期自动释放库存   
        /// </summary>
        public int StockReleaseType { get; set; }

        /// <summary>
        /// 是否已经释放
        /// </summary>
        public bool IsRelease { get; set; }

        #region other
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public Seckill()
        {
            Classify = SeckillClassify.Mall;
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
            Items = new List<SeckillProductSpec>();
            PartTimeList = new List<int>();
            DPTList = new List<DailyPartTime>();
        }
    }

    /// <summary>
    /// 秒杀商品
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SeckillProductSpec
    {
        public long ProductID { get; set; }
        public string ProductName { get; set; }

        /// <summary>
        /// 指向ProductSpec表的ID
        /// </summary>
        public long SpecID { get; set; }

        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格名称,指向ProductSpec表的PropertyValueNames
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 秒杀金额
        /// </summary>
        public decimal SeckillPrice { get; set; }

        /// <summary>
        /// 投放表ID
        /// </summary>
        public long PutInId { get; set; }

        /// <summary>
        /// 自定义Id 单个活动内唯一
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 需支付价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 需支付积分
        /// </summary>
        public decimal Points { get; set; }
    }

    /// <summary>
    /// 秒杀每日可用时段
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DailyPartTime {
        /// <summary>
        /// 星期(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public int Week { get; set; }

        /// <summary>
        /// 适用时段[开始]
        /// </summary>
        public TimeSpan TimeBegin { get; set; }

        /// <summary>
        /// 适用时段[结束]
        /// </summary>
        public TimeSpan TimeEnd { get; set; }
    }
}
