using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 微信用户信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WXUserInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 用户是否订阅该公众号标识，值为0时，代表此用户没有关注该公众号，拉取不到其余信息。
        /// </summary>
        public int Subscribe { get; set; }
        /// <summary>
        /// OPenID
        /// </summary>
        public string Openid { get; set; }
        /// <summary>
        /// 微信昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 微信性别
        /// </summary>
        public GenderType Sex { get; set; }
        /// <summary>
        /// 语言
        /// </summary>
        public string Language { get; set; }
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 省份
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 国家
        /// </summary>
        public string Country { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Headimgurl { get; set; }
        /// <summary>
        /// 订阅时间(时间戳)
        /// </summary>
        public long Subscribe_timestamp { get; set; }
        /// <summary>
        /// 订阅时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Subscribe_time { get; set; }
        /// <summary>
        /// 取消订阅时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CancleSubscribe_time { get; set; }
        /// <summary>
        /// 第三方托管平台唯一ID
        /// </summary>
        public string Unionid { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 用户分组ID
        /// </summary>
        public int Groupid { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 是否关联到微信
        /// </summary>
        public bool IsRelateUser { get; set; }

        public WXUserInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            IsRelateUser = false;
        }

    }
}
