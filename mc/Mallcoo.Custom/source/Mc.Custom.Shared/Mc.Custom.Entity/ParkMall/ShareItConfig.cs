using Mc.Custom.Enum.JMJT;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ParkMall
{
    /// <summary>
    /// 
    /// </summary>
    public class ShareItConfig: LBaseMPEntity
    {
        /// <summary>
        /// 海报标题
        /// </summary>
        public string PosterTitle { get; set; }
        /// <summary>
        /// 海报图片
        /// </summary>
        public string PosterImg { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareItTitle { get; set; }
        /// <summary>
        /// 分享图片
        /// </summary>
        public string ShareItImg { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Begin { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime End { get; set; }
    }
}
