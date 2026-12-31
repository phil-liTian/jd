using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 生成PDF文件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GeneratePDF : IAutoIncr<long>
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
        /// 下载类型
        /// </summary>
        public PQRTDownloadType Type { get; set; }

        /// <summary>
        /// 小票二维码ID
        /// </summary>
        [BsonElement(SmallTicketQrCode.STQCID)]
        public long SmallTicketQrCodeID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        [BsonElement(DeliveryPoint.DPID)]
        public long DeliveryPointID { get; set; }

        /// <summary>
        /// 查询数量(开始)
        /// </summary>
        public int StartIndex { get; set; }

        /// <summary>
        /// 查询数量(结束)
        /// </summary>
        public int EndIndex { get; set; }

        /// <summary>
        /// 是否已经生成好PDF
        /// </summary>
        public bool IsDownLoad { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownLoadUrl { get; set; }

        /// <summary>
        /// 失败描述
        /// </summary>
        public string DownLoadDesc { get; set; }

        /// <summary>
        /// 下载时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DownLoadTime { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportExcelStatus Status { get; set; }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public GeneratePDF()
        {
            Status = ExportExcelStatus.Queue;
            IsDownLoad = false;
            CreateTime = DateTime.Now;
        }

    }
}
