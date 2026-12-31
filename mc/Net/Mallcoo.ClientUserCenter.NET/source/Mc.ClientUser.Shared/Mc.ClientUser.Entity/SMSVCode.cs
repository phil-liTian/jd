using Mc.ClientUser.Enum;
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
    /// 用户中心短信验证码，索引字段 MalID,Mobile
    /// </summary>
    [BsonIgnoreExtraElements]
   
    public class SMSVCode : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 短信内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 发送结果
        /// </summary>
        public string SendResult { get; set; }
        /// <summary>
        /// 验证码类型
        /// </summary>
        public SMSType SMSType
        {
            get;
            set;
        }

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
        /// 验证次数
        /// </summary>
        public int CheckNumber { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Mall.Enum.Status Status { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public SMSVCode()
        {
            DateTime now = DateTime.Now;
            CreateTime = now;
            ExpiredTime = now.AddMinutes(30);
            Status = Mall.Enum.Status.Normal;
        }
    }
}
