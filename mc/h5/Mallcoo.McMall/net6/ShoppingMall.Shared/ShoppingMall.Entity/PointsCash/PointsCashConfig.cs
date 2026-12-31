using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.PointsCash
{
    /// <summary>
    /// 积分抵现活动配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PointsCashConfig:BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 默认 积分金额比例（金额）
        /// </summary>
        public decimal RateMoney { get; set; }

        /// <summary>
        /// 默认  积分金额比例（积分）
        /// </summary>
        public decimal RatePoints { get; set; }

        /// <summary>
        /// 卡等级 积分兑换比例配置
        /// </summary>
        public List<PointsCashCardLevel> CardRateList { get;set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public PointsCashConfig()
        {
            Status = Status.Normal;
            CardRateList=new List<PointsCashCardLevel>();
        }
    }
}
