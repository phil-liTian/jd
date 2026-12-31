using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniAppAutoUpgradeRecord : BaseEntity, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long TemplateId { get; set; }

        /// <summary>
        /// 升级版本
        /// </summary>
        public string UpgradeVersion { get; set; }

        /// <summary>
        /// 开始升级时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginUpgradeTime { get; set; }

        /// <summary>
        /// 升级所对应的批次数据
        /// </summary>
        public long UpgradeBatchNo { get; set; }

    }
}
