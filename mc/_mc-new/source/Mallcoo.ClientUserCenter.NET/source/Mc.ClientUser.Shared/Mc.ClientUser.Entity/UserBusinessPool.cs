using Mc.ClientUser.Enum;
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
    /// 用户业务池
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserBusinessPool: IAutoIncr<long>
    {
         /// <summary>
         ///自增主键
         /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 业务池类型;0:未配置|1:会员池|2:积分池|3:会员积分池
        /// </summary>
        public BusinessType BusinessType { get; set; }
        /// <summary>
        /// 业务池名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商场IDList
        /// </summary>
        public List<long> IDList { get; set; }
        /// <summary>
        /// 私有化CRM业务池id
        /// </summary>
        public long PrivateCRMBusinessPoolID { get; set; }

        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

    }
}
