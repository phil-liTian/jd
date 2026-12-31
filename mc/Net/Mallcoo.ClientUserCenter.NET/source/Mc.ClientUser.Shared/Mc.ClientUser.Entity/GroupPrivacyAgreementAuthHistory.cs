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
    /// 集团隐私协议授权记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupPrivacyAgreementAuthHistory : IAutoIncr<long>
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
        /// 潜客ID
        /// </summary>
        public string LightUserID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户协议ID
        /// </summary>
        public long UserAgreementID { get; set; }
        /// <summary>
        /// 协议版本名称
        /// </summary>
        public string AgreementVersionName { get; set; }
        /// <summary>
        /// 数据来源-授权环境
        /// </summary>
        public DataSource DataSource { get; set; }
        /// <summary>
        /// 是否已撤回
        /// </summary>
        public bool IsRevoked { get; set; }
        /// <summary>
        /// 撤回时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RevokeTime { get; set; }
        /// <summary>
        /// 数据来源-撤回环境
        /// </summary>
        public DataSource? RevokeDataSource { get; set; }
        #region 基础字段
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
        public GroupPrivacyAgreementAuthHistory()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
