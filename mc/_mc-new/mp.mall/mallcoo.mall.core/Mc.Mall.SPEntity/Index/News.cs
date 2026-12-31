using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 通知公告
    /// </summary>
    [BsonIgnoreExtraElements]
    public class News : IAutoIncr<long>
    {  
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title;

        /// <summary>
        /// 类别(发布类型)
        /// </summary>
        public string Category;

        /// <summary>
        /// 类别ID(发布类型ID)
        /// </summary>
        public int? CategoryID;

        /// <summary>
        /// 发布平台ID 1|运营平台 2|IMS智能营销 3|BI数据分析 4|云CRM 5|商管平台 6|服务市场 7|ME数据统计 8|开放平台 9|接口监控平台 10|店铺销售监控系统
        /// </summary>
        public int? PlatformID;

        /// <summary>
        /// 发布平台
        /// </summary>
        public string Platform;

        /// <summary>
        /// 内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 发布开始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PubDateStart;

        /// <summary>
        /// 发布结束日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PubDateEnd;
        
        /// <summary>
        /// 发布状态（1：正常； -1：已删除）
        /// </summary>
        public Status Status;

        /// <summary>
        /// IP
        /// </summary>
        public string IP;

        /// <summary>
        /// 发布人
        /// </summary>
        public string Creator;

        /// <summary>
        /// 发布人ID
        /// </summary>
        public long? CreatorID;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Createtime;

        /// <summary>
        /// 修改者
        /// </summary>
        public string UpdateUser;

        /// <summary>
        /// 修改者ID
        /// </summary>
        public long? UpdateUserID;

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public News()
        {
            PubDateStart = DateTime.Now;
            PubDateEnd = DateTime.Now;
            Createtime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
