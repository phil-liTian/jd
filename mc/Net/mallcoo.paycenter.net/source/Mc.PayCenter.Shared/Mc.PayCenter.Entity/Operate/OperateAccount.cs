using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 运营管理商场关系
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OperateAccount: IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 最后一次修改人ID
        /// </summary>
        public long LastUserID { get; set; }

        /// <summary>
        /// 最后一次修改人
        /// </summary>
        public string LastUserName { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public string LastUpdateTime { get; set; }

    }
}
