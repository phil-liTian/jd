#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// SNS用户Token
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserSNSToken : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// APPID
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 授权的令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 第三方授权码
        /// </summary>
        public string AuthCode { get; set; }

        #region 基础字段
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public UserSNSToken()
        {
            CreateTime = UpdateTime = DateTime.Now;
            this.Status = Status.Normal;
        }
    }
}
