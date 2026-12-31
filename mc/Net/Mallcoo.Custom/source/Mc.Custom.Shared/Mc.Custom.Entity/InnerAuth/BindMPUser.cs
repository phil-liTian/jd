using Mc.Custom.Enum;
using Mc.Custom.Enum.InnerAuth;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.InnerAuth
{
    /// <summary>
    /// 第三方平台用户信息与猫酷用户绑定关系表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BindMPUser : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 第三方用户信息
        /// <summary>
        /// 第三方项目名称
        /// </summary>
        public string PrjName { get; set; }

        /// <summary>
        /// 第三方用户ID
        /// </summary>
        public string AccountID { get; set; }

        /// <summary>
        /// 第三方用户名
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        #region 猫酷后台用户信息

        /// <summary>
        /// MallName
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 猫酷用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 猫酷用户密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// ShopName
        /// </summary>
        public string ShopName { get; set; }
        #endregion

        /// <summary>
        /// 状态
        /// </summary>
        public BindUserStatus Status { get; set; } = BindUserStatus.Bind;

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
    }
}
