using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 各渠道券模板变更通知任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RuleChangeNotifyTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券平台类别（PlatformType枚举）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 卡券券模板ID（各券模块自己的ID）
        /// </summary>
        public long PlatformID { get; set; }

        /// <summary>
        /// 卡券模板编号（各券模块自己的编号）
        /// </summary>
        public string PlatformRuleNo { get; set; }

        /// <summary>
        /// 1：待执行，2：执行成功，3：执行失败
        /// </summary>
        public int TaskStatus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
