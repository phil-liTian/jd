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
    /// 闸机数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Gate : IEntity<string>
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]

        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 通道编号
        /// </summary>
        public string PassNum { get; set; }

        /// <summary>
        /// 开闸时间
        /// </summary>
        public DateTime OpenTime { get; set; }

        public Gate()
        {
            CreateTime = DateTime.Now;
        }
    }
}
