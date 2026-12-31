using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 商户抽样复审统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopSampleReVerifyStatistic : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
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
        /// 统计时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StatisticDate { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        public long Count { get; set; }
        /// <summary>
        /// 商户抽样比例值(1/N)
        /// </summary>
        public long ShopSampleProprotion { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopSampleReVerifyStatistic()
        {
            UpdateTime = DateTime.Now;
        }
    }
}
