using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class DownLoadTask : IAutoIncr<long>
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
        /// 后台用户姓名
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 导出任务类型
        /// </summary>
        public DownLoadType DownLoadType { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public string FilterExp { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public DownLoadStatus DownLoadStatus { get; set; }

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
        /// 结束导出时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExportEndTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public DownLoadTask()
        {
            DownLoadStatus = DownLoadStatus.Queue;//默认排队中
            CreateTime = DateTime.Now;
        }
    }
}
