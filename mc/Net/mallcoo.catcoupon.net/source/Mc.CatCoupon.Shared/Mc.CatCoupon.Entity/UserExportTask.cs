using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 用户导出任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserExportTask : IAutoIncr<long>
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
        /// 查询条件(JSON字符串)
        /// </summary>
        public string QueryString { get; set; }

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
        /// 要导出的数量
        /// </summary>
        public long Count { get; set; }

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
        /// 默认构造函数
        /// </summary>
        public UserExportTask()
        {
            //Status = ExportTaskStatus.Queue;
            CreateTime = DateTime.Now;
        }
    }
}
