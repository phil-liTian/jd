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
    /// 小程序自动升级计划
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniAppAutoUpgradeTask : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public AutoUpgradeTaskType TaskType { get; set; }

        /// <summary>
        /// 计划执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PlanExecuteTime { get; set; }

        /// <summary>
        /// 自动更新版本记录的主键，标记是哪个版本
        /// </summary>
        public long UpgradeVersionNo { get; set; }

        /// <summary>
        /// appid列表
        /// </summary>
        public List<AppIdData> AppIdDataList { get; set; }

        /// <summary>
        /// 升级任务状态
        /// </summary>
        public AutoUpgradeTaskState State { get; set; }
    }

    /// <summary>
    /// APPID 数据
    /// </summary>
    public class AppIdData
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 升级状态
        /// </summary>
        public AutoUpgradeTaskState State { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 最后执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastUpdateTime { get; set; }
    }
}
