using Mc.CardVoucher.Enum.Basic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.Statistics
{
    /// <summary>
    /// 累计核销统计实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TotalVerifyStatisticsV2 : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券模板ID（CardVoucherRule.ID）
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 核销数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 撤销核销数量
        /// 核销的券中，又被当前商户或商场撤销核销的数量
        /// </summary>
        public long CancelCount { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 统计类别
        /// </summary>
        public StatisticsType StatisticsType { get; set; }

        /// <summary>
        /// 唯一值
        /// </summary>
        public string Only { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public TotalVerifyStatisticsV2()
        {
            CancelCount = 0;
        }
    }
}
