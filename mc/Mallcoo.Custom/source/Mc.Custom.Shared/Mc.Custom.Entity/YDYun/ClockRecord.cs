using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
长风大悦城
运动云
*/
namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 打卡记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ClockRecord : IEntity<string>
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
        /// 打卡来源 1|闸机，
        /// </summary>
        public int ClockSource { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }


        public ClockRecord()
        {
            CreateTime = DateTime.Now;
        }

        public ClockRecord(long mallID, string cardID, int clockSource, string remark = "")
            :this()
        {
            MallID = mallID;
            CardID = cardID;
            ClockSource = clockSource;
            Remark = remark;
        }
    }
}
