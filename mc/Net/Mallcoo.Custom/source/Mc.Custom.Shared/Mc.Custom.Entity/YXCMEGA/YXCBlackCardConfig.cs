using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YXCMEGA
{
    /// <summary>
    /// 漕河泾 黑卡 活动- 配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class YXCBlackCardConfig : LBaseMPEntity
    {
        /// <summary>
        /// 配置编号 - 
        /// </summary>
        public string ConfigNo { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签ID
        /// </summary>
        public long? MemberTagID { get; set; }
        /// <summary>
        /// 标签ID
        /// </summary>
        public long? CRMTagID { get; set; }

        /// <summary>
        /// 标签name
        /// </summary>
        public string MemberTagName { get; set; }

        /// <summary>
        /// 已导出数量
        /// </summary>
        public int ExportedNum { get; set; }

        /// <summary>
        /// 背景图
        /// </summary>
        public string BGImage { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public BasicStatus Status { get; set; }


    }
}
