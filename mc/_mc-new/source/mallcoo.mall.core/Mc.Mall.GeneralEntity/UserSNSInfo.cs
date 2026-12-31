using Mc.Mall.Enum;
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
    public class UserSNSInfo : IAutoIncr<long>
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
        /// SNS的类别
        /// </summary>
        public SNSType SNSEnum { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { set; get; }
    }
}
