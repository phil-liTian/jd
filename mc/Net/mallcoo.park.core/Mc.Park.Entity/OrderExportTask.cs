using Mc.Park.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 订单导出任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class OrderExportTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 数据库链接
        /// </summary>
        public string ConnectionString { get; set; }

        /// <summary>
        /// 数据库名称
        /// </summary>
        public string DatabaseName { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        public string CollectionName { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        public string SecondCollectionName { get; set; }

        /// <summary>
        /// 第一个区间段时间
        /// </summary>
        public string FirstRangeTime { get; set; }

        /// <summary>
        /// 第二个区间段时间
        /// </summary>
        public string SecondRangeTime { get; set; }

        /// <summary>
        /// 是否有两张表
        /// </summary>
        public bool IsHasTwoCollection { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public string SecondFilter { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public string Filter { get; set; }

        /// <summary>
        ///  排序条件
        /// </summary>
        public string Sorter { get; set; }

        /// <summary>
        /// 默认 以_id,{$gt:{0}}/{$gt:new ObjectId(\"{0}\")}
        /// </summary>
        public string SkipExp { get; set; }

        /// <summary>
        /// 单个文件限制记录数
        /// </summary>
        public int limit { get; set; }

        /// <summary>
        /// 字段集
        /// </summary>
        public List<string> Fields { get; set; }

        /// <summary>
        /// 字段显示名称，与字段集中的关系为一一对应的关系
        /// </summary>
        public List<string> DisplayFieldNames { get; set; }

        /// <summary>
        /// 扩展项
        /// </summary>
        public List<Extension> Extensions { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportStatus ExportStatus { get; set; }

        /// <summary>
        /// 导出敏感字符权限(默认为true)
        /// </summary>
        public bool IsSensitive { get; set; }

        /// <summary>
        /// 下载Url
        /// </summary>
        public string DownLoadUrl { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string BusinessName { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 自定义名称
        /// </summary>
        public string CustomName { get; set; }

        /// <summary>
        /// 下载次数
        /// </summary>
        public int DownLoadCount { get; set; }

        /// <summary>
        /// 无参构造
        /// </summary>
        public OrderExportTask()
        {
            CreateTime = DateTime.Now;
            Fields = new List<string>();
            DisplayFieldNames = new List<string>();
            Extensions = new List<Extension>();
            DownLoadCount = 0;
            IsSensitive = true;
            IsHasTwoCollection = false;
            SecondCollectionName = "";
        }
    }

    [Serializable]
    [BsonIgnoreExtraElements]
    public class Extension
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Field { get; set; }
        
        /// <summary>
        /// 字段对应的字典
        /// </summary>
        public string FieldDict { get; set; }
    }
}
