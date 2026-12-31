using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    [BsonIgnoreExtraElements]
    public class VCodeInfo : IEntity<string>
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号或GUID
        /// </summary>
        public string KeyWord { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 类型，短信：1,图形：2
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 场景：注册，登录，找回密码等等
        /// </summary>
        public MobileType Scene { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
        /// <summary>
        /// 尝试次数
        /// </summary>
        public int TryCount { get; set; }
        /// <summary>
        /// 是否已验证
        /// </summary>
        public bool IsVerified { get; set; }
        /// <summary>
        /// 发送结果
        /// </summary>
        public bool Result { get; set; }

        public VCodeInfo()
        {
            CreateTime = DateTime.Now;
            ExpiredTime = DateTime.Now.AddMinutes(30);
            Result = true;
        }
    }
}
