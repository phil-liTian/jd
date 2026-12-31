using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MallCard
{
    [BsonIgnoreExtraElements]
    public class MallCardGradeChangeBlackList : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 后台操作人ID
        /// </summary>
        [BsonIgnore]
        public long UserMPID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        [BsonIgnore]
        public string CardNo { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        [BsonIgnore]
        public string CardTitle { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}
