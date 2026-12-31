using Mc.Custom.Enum.Community;
using Mc.Custom.Enum.XYTGH;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XYTGH
{
    /// <summary>
    /// 小桔充电桩权益
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XiaoJuRight: LIDEntity
    {
        /// <summary>
        /// 权益code
        /// </summary>
        public string RightCode { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }
        /// <summary>
        ///写入时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 使用状态
        /// </summary>
        public UseStatus UseStatus { get; set; }
        /// <summary>
        ///使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UseTime { get; set; }
        /// <summary>
        ///过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpireTime { get; set; }
        /// <summary>
        /// 减免金额（记录时的设置金额）
        /// </summary>
        public double Price { get; set; }
        /// <summary>
        /// 业务ID(必填，根据该字段判断唯一性)  
        /// </summary>
        public string RefID { get; set; }
        ///// <summary>
        ///// 使用log
        ///// </summary>
        //public List<UseLog> UseLog { get; set; }
        /// <summary>
        /// 生效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TakeEffectTime { get; set; }
    }
    /// <summary>
    /// 使用log
    /// </summary>
    public class UseLog
    {
        /// <summary>
        ///写入时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 当前使用状态
        /// </summary>
        public UseStatus UseStatus { get; set; }

    }
}
