using System;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 用户状态变更表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChangeUserStatusHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        ///// <summary>
        ///// 用户ID
        ///// </summary>
        //public long UserID { get; set; }

        ///// <summary>
        ///// 会员卡表ID
        ///// </summary>
        //public long MallCardID { get; set; }

        /// <summary>
        /// 对应表格主键ID
        /// </summary>
        public long TableKeyID { get; set; }

        /// <summary>
        /// 修改的状态
        /// </summary>
        public Status UpdateStatus { get; set; }

        /// <summary>
        /// 对应解冻冻结类型（User冻结解冻 、 MallCard冻结解冻、Shop冻结解冻）
        /// </summary>
        public UserUpdateStatusType UserUpdateStatusType { get; set; }

        /// <summary> 
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        public ChangeUserStatusHistory()
        {
            CreateTime = DateTime.Now;
        }
    }
}
