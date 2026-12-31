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
    /// 直播数据导入任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class LiveGoodsDataImportTask : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 小程序主键ID
        /// </summary>
        public long WinxAppId { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        public bool IsFinished { get; set; }

        /// <summary>
        /// 无意义，暂时不用
        /// </summary>
        public bool FinishedTime { get; set; }

        /// <summary>
        /// 数据数量
        /// </summary>
        public long DataCount { get; set; }
    }
}
