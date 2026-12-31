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
    /// 生成二维码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GenerateQRCode : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 小票二维码ID
        /// </summary>
        [BsonElement(SmallTicketQrCode.STQCID)]
        public long SmallTicketQrCodeID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        //[BsonElement(PutInCouponManage.PICMID)]
        [BsonElement("PICMID")]
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 投放点ID
        /// </summary>
        [BsonElement(DeliveryPoint.DPID)]
        public long DeliveryPointID { get; set; }

        /// <summary>
        /// 是否已经全部生成
        /// </summary>
        public bool IsComplate { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatTime { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportExcelStatus Status { get; set; }

        /// <summary>
        /// 是否让后台操作
        /// </summary>
        public bool IsBackGroudOpe { get; set; }

        /// <summary>
        /// 错误次数
        /// </summary>
        public int ErrCount { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GenerateQRCode()
        {
            ErrCount = 0;
            IsBackGroudOpe = false;
            Status = ExportExcelStatus.Queue;
            IsComplate = false;
            CreatTime = DateTime.Now;
            Desc = "";
        }

    }
}
