using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity.Basic
{
    /// <summary>
    /// 应用密钥表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppKey : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 应用类型ID
        /// </summary>
        public const string AppKeyID = "AppKeyID";

        #endregion

        /// <summary>
        /// 应用类型ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 应用ID集合
        /// </summary>
        public List<string> AppIDList { get; set; }

        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 是否为临时有效
        /// </summary>
        public bool IsTemporary { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 废除人ID
        /// </summary>
        public long AnnulID { get; set; }

        /// <summary>
        /// 废除人
        /// </summary>
        public string AnnulName { get; set; }

        /// <summary>
        /// 废除时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AnnulTime { get; set; }
    }
}
