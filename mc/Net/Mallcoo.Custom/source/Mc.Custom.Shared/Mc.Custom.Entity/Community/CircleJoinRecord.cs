using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 新天地-加入圈子的记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CircleJoinRecord: IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        #region 
        /// <summary>
        /// 发布ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        #endregion
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 圈子名称
        /// </summary>
        public string CircleName { get; set; }
        /// <summary>
        /// 加入时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime JoinTime { get; set; }
    }
}
