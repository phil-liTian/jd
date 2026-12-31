using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.QROpenMallCard
{
    /// <summary>
    /// 二维码开卡
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class QROpenMallCardInfo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTypeName { get; set; }
        /// <summary>
        /// 是否已使用
        /// </summary>
        public bool IsUse { get; set; }
        /// <summary>
        /// 使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UseTime { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 二维码内容
        /// </summary>
        public string QRData { get; set; }
        /// <summary>
        /// des
        /// </summary>
        public string salt1 { get; set; }
        /// <summary>
        /// md5
        /// </summary>
        //public string salt2 { get; set; }
    }
}
