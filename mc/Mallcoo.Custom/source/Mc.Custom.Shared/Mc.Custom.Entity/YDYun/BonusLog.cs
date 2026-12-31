using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 赠送积分记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 积分来源 1|闸机，2|跑步仓 3|扫码
        /// </summary>
        public int BonusSource { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 相关ID
        /// </summary>
        public string RefID { get; set; }




        public BonusLog()
        {
            CreateTime = DateTime.Now;
        }

        public BonusLog(long mallID, string cardID, string cardNo, int bonusSource, string refID,string remark = "")
            :this()
        {
            MallID = mallID;
            CardID = cardID;
            BonusSource = bonusSource;
            RefID = refID;
            Remark = remark;
        }
    }
}
