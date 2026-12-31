using Mc.Mall.Enum;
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
    /// SNS用户事件
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WXUserSNSEvent : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 各个授权SNS的唯一标识
        /// </summary>
        public string OauthID { get; set; }

        /// <summary>
        /// 微信公共账号
        /// </summary>
        public string WeixinID { get; set; }

        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSEnum { get; set; }

        /// <summary>
        /// SNS事件
        /// </summary>
        public SNSEventType Event { get; set; }

        /// <summary>
        /// 票据标识
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 票据ID | 11000001
        /// </summary>
        public string TicketID { get; set; }

        /// <summary>
        /// 状态 
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public WXUserSNSEvent()
        {
            CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Status = Status.Normal;
        }
    }
}
