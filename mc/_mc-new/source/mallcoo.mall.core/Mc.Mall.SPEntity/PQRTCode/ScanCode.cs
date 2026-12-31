using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PQRTCode
{
    /// <summary>
    /// 扫码信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ScanCode : IEntity<string>
    {
        /// <summary>
        /// 扫码ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发券ID
        /// </summary>
        //[BsonElement(SendCouponInfo.SCIID)]
        [BsonElement("SCIID")]
        public string SendCouponInfoID { get; set; }

        /// <summary>
        /// 小票二维码详情ID
        /// </summary>
        [BsonElement(SmallTicketQrCodeInfo.STQCIID)]
        public string SmallTicketQrCodeInfoID { get; set; }

        /// <summary>
        /// 扫描用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string WXOpenID { get; set; }

        /// <summary>
        /// 扫码时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ScanCodeTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ScanCode()
        {
            ScanCodeTime = DateTime.Now;
        }
    }
}
