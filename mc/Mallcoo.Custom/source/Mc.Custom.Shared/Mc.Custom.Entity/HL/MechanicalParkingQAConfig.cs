using Mc.Custom.Enum.GHHL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HL
{
    /// <summary>
    /// 恒隆 机械车位 会话 配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MechanicalParkingQAConfig : LBaseMPEntity
    {
      
        /// <summary>
        /// 客服电话
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 管理员昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

    }



}
