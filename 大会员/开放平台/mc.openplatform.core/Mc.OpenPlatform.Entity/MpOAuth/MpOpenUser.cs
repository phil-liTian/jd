using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 开放平台关联用户信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MpOpenUser : IEntity<string>
    {
        /// <summary>
        /// 主建
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public UserType Type { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 第三方系统类型ID
        /// </summary>
        [BsonElement(ThirdPartySysType.TPSTID)]
        public string ThirdPartySysTypeID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public MpOpenUser()
        {

        }
    }
}
