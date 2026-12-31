using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 导出任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExportTask : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 导出任务类型
        /// </summary>
        public ExportTaskType ExportTaskType { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public string FilterExp { get; set; }
        //public Expression<Func<object, bool>> FilterExp { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportTaskStatus Status { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始导出时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExportInTime { get; set; }
        /// <summary>
        /// 已经重试次数
        /// </summary>
        public int RetriedTimes { get; set; }

        /// <summary>
        /// 导出记录
        /// </summary>
        [BsonIgnoreIfNull]
        public List<ExportRecord> DownloadRecord { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ExportTask()
        {
            Status = ExportTaskStatus.Queue;
            CreateTime = DateTime.Now;
        }
    }

    public class ExportRecord
    {

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExcuteTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ExportTaskStatus Status { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
