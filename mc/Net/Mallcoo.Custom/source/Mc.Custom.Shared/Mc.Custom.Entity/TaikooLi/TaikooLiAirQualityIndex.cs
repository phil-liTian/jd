using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TaikooLi
{
    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAirQualityIndex : IAutoIncr<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 城市ID
        /// </summary>
        public string CityId { get; set; }
        /// <summary>
        /// 城市名称
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 二氧化硫
        /// </summary>
        public string So2 { get; set; }
        /// <summary>
        /// 二氧化硫 24H
        /// </summary>
        public string So2_24 { get; set; }
        /// <summary>
        /// 二氧化氮
        /// </summary>
        public string No2 { get; set; }
        /// <summary>
        /// 二氧化氮 24H
        /// </summary>
        public string No2_24 { get; set; }
        /// <summary>
        /// 一氧化碳
        /// </summary>
        public string Co { get; set; }
        /// <summary>
        /// 一氧化碳 24H
        /// </summary>
        public string Co_24 { get; set; }
        /// <summary>
        /// 臭氧
        /// </summary>
        public string O3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string O3_8 { get; set; }
        /// <summary>
        /// 臭氧 24H
        /// </summary>
        public string O3_24 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Pm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Pm10_24 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Pm25 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Pm25_24 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ISo2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string INo2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ICo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IO3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IO3_8 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IPm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IPm25 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Aqi { get; set; }
        /// <summary>
        /// 主要污染物
        /// </summary>
        public string PrimaryPollutant { get; set; }
        /// <summary>
        /// 质量
        /// </summary>
        public string Quality { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TimePoint { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Aqiinfo AqiInfo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ParentID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class Aqiinfo
    {
        /// <summary>
        /// 风等级
        /// </summary>
        public string Level { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Color { get; set; }
        /// <summary>
        /// 影响人群
        /// </summary>
        public string Affect { get; set; }
        /// <summary>
        /// 预计影响人群
        /// </summary>
        public string Measure { get; set; }
    }




}
