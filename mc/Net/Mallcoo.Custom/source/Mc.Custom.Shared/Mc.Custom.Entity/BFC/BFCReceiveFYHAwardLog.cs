using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BFC
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class BFCReceiveFYHAwardLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 卡ID
        /// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        ///    会员卡等级
        /// </summary>
        public ClientUser.Enum.CardLevel CardLevel { get; set; }
        /// <summary>
        ///  当前会员卡名称（等级）
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡代码
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 是否发送成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
