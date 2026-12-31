using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 集团用户协议
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupUserAgreement : IAutoIncr<long>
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
        /// 协议名称
        /// </summary>
        public string AgreementName { get; set; }
        /// <summary>
        /// 协议版本名称
        /// </summary>
        public string AgreementVersionName { get; set; }
        /// <summary>
        /// 协议显示模式（0:标准，1:自定义，2:自定义2.0）
        /// </summary>
        public int AgreementShowType { get; set; }
        /// <summary>
        /// 协议内容
        /// </summary>
        public string AgreementContent { get; set; }
        /// <summary>
        /// 是否启用(生效)
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 自定义协议内容
        /// </summary>
        public string AgreementDiyContent { get; set; }
        /// <summary>
        /// 是否强制确认
        /// </summary>
        public bool IsForcedConfirmation { get; set; }
        /// <summary>
        /// 是否默认选中
        /// </summary>
        public bool IsDefultChecked { get; set; }

        /// <summary>
        /// 用户隐私协议名称
        /// </summary>
        public string PrivacyAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议内容
        /// </summary>
        public string PrivacyAgreementContent { get; set; }
        /// <summary>
        /// 是否开启隐私授权
        /// </summary>
        public bool IsPrivacy { get; set; }
        /// <summary>
        /// 隐私提示文案
        /// </summary>
        public string PrivacyTipsContent { get; set; }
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
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupUserAgreement()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
