using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    public class DollMachineRecord:LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 操作时间
        /// </summary>
        [SubDisplayName("操作时间",6)]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperationTime { get; set; }

        /// <summary>
        /// 扣除的积分值
        /// </summary>
        [SubDisplayName("扣除的积分值", 5)]
        public int Points { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public int CardLevel { get; set; }

        [BsonIgnore]
        [SubDisplayName("ID", 1)]
        public long id { get { return ID; } }

        [BsonIgnore]
        [SubDisplayName("用户名", 2)]
        public string uname { get { return UserName; } }

        [BsonIgnore]
        [SubDisplayName("会员等级", 3)]
        public string cname { get { return CardName; } }

        [BsonIgnore]
        [SubDisplayName("会员卡号", 4)]
        public string cNo { get { return CardNo; } }


    }
}
