using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CardVoucher.Entity.CatManager
{
    [BsonIgnoreExtraElements]
    public class CatMallMiniAppConfig : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string FileUrl { get; set; }

        public string ThumbMediaId { get; set; }

        public string MiniProgrameAppId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AppIdUpdateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public CatMallMiniAppConfig()
        {
            CreateTime = DateTime.Now;
        }
    }
}
