using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class DistributionActivity : Repository.IEntity.IAutoIncr<long>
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
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime STime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ETime { get; set; }

        /// <summary>
        /// 分销奖励补贴总上限[仅限1到999999的正整数]
        /// 单位：金额（分）
        /// </summary>
        public long TotalCap { get; set; }

        /// <summary>
        /// 总分销奖金 - 原子化操作，需要设置为long类型
        /// 单位：金额（分）
        /// </summary>
        public long TotalIncome{ get; set; }

        /// <summary>
        /// 单人分销奖励补贴上限
        /// 单位：金额（分）
        /// </summary>
        public long UserCap { get; set; }

        /// <summary>
        /// 佣金计算方式
        /// </summary>
        public CommissionType CommissionType { get; set; }
        
        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnLine { get; set; }

        /// <summary>
        /// 分销商品总数，用于统计字段
        /// </summary>
        public long ItemsCount { get; set; }

        /// <summary>
        /// 分销活动类型
        /// </summary>
        public DisActivityType DisActivityType { get; set; }

        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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
        public DistributionActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
            CommissionType = CommissionType.ByRate;//默认按比例计算佣金
        }
    }
}
