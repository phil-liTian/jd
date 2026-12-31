using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YuYuan
{
    /// <summary>
    /// 小电充电宝会员
    /// </summary>
    public class XiaoDianMember: LBaseMPEntity
    {
        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OpenCardTime { get; set; }
    }
}
