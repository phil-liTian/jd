using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 用户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class User : IAutoIncr<long>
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
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }
    }
}
