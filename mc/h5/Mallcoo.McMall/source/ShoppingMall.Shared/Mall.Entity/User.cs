using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 用户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class User : Repository.IEntity.IAutoIncr<long>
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
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户openID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 会员卡信息
        /// </summary>
        public string CardNo { get; set; }

        public string GetName()
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                return this.NickName;
            }
            else
            {
                return this.Name;
            }
        }
    }
}
