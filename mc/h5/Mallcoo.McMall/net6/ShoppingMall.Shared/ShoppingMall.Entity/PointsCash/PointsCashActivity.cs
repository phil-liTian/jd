using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.PointsCash
{

    /// <summary>
    /// 积分抵现活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PointsCashActivity: BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称（限制20字）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动起始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }


        /// <summary>
        /// 参与类型 1  全部商户  2 部分商户
        /// </summary>
        public PointsCashJoinType JoinType { get; set; }

        /// <summary>
        /// 参与商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 是否开启预算
        /// </summary>
        public bool OpenBudget { get; set; }

        /// <summary>
        /// 总预算（单位分）
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 剩余预算（单位分）
        /// </summary>
        public long RemainBudget { get; set; }

        /// <summary>
        /// 预算说明（限制30字）
        /// </summary>
        public string BudgetDesc { get; set; }

        /// <summary>
        /// 订单优惠占比（不填则按照100%）
        /// </summary>
        public decimal? DiscountRate { get; set; }

        /// <summary>
        /// 单笔订单最高抵现(不填按照最高计算)
        /// </summary>
        public decimal? SingleOrderMax { get; set; }

        /// <summary>
        /// 单日最高抵现
        /// </summary>
        public decimal? SingleDayMax { get; set; }

        /// <summary>
        /// 活动最高抵现（不填则不限）
        /// </summary>
        public decimal? ActivityMax { get; set; }

        /// <summary>
        /// 每日限次（不填则不限）
        /// </summary>
        public int? DailyLimit { get; set; }

        /// <summary>
        /// 活动限次 （不填则不限）
        /// </summary>
        public int? ActivityLimit { get; set; }

        /// <summary>
        /// 订单实付满额（不填则不限）
        /// </summary>
        public decimal? OrderThreshold { get; set; }

        /// <summary>
        /// 优惠叠加配置
        /// </summary>
        public List<PromotionFlodType> FoldConfigList { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public PointsCashActivity()
        {
            Status = Status.Normal;
            FoldConfigList = new List<PromotionFlodType>();
            ShopIDList=new List<long>();
        }
    }
}
