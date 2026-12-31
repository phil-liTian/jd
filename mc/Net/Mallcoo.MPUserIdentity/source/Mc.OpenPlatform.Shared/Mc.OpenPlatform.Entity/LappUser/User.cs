using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Enum.LappUser;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity.LappUser
{
    /// <summary>
    /// 用户表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class User : IEntity<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///身份证号
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        ///性别 
        /// </summary>
        public GenderType Gender { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UMobile { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
}
