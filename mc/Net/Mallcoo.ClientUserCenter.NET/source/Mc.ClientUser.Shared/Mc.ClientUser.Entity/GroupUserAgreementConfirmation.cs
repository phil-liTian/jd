using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 集团用户协议确认
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupUserAgreementConfirmation : IAutoIncr<long>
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 确认项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户协议ID
        /// </summary>
        public long UserAgreementID { get; set; }
        /// <summary>
        /// 协议类型模式（0:标准，1:自定义，2:自定义2.0）
        /// </summary>
        public int AgreementType { get; set; }
        /// <summary>
        /// 是否确认自定义协议2.0
        /// </summary>
        public bool IsConfirmationCustomAgreement { get; set; }
        /// <summary>
        /// 确认的自定义协议ID集合
        /// </summary>
        public List<long> CustomAgreementIDList { get; set; }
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
        public GroupUserAgreementConfirmation()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
