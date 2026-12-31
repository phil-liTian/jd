using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TaikooLi
{
    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAirQualityIndexResponse : ResponseModel<TaikooLiAirQualityIndexModel>
    {

    }

    /// <summary>
    /// 质量详细
    /// </summary>
    public class AqiinfoModel
    {
        /// <summary>
        /// 二级
        /// </summary>
        public string level { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string color { get; set; }
        /// <summary>
        /// 空气质量可接受，但某些污染物可能对极少数异常敏感人群健康有较弱影响
        /// </summary>
        public string affect { get; set; }
        /// <summary>
        /// 极少数异常敏感人群应减少户外活动
        /// </summary>
        public string measure { get; set; }
    }

    /// <summary>
    /// 区域
    /// </summary>
    public class PositionItem
    {
        /// <summary>
        /// 滨江
        /// </summary>
        public string positionname { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string so2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string so224 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string no2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string no224 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string co { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string co24 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o38 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o324 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm1024 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm2_5 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm2_524 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string iso2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ino2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ico { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string io3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string io38 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ipm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ipm2_5 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string aqi { get; set; }
        /// <summary>
        /// 细颗粒物(PM2.5)
        /// </summary>
        public string primarypollutant { get; set; }
        /// <summary>
        /// 轻度污染
        /// </summary>
        public string quality { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string timepoint { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string color { get; set; }
    }

    /// <summary>
    /// 阿里空气质量查询返回
    /// </summary>
    public class AirQualityIndexModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string cityid { get; set; }
        /// <summary>
        /// 杭州
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string so2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string so224 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string no2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string no224 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string co { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string co24 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o38 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o324 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm1024 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm2_5 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm2_524 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string iso2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ino2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ico { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string io3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string io38 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ipm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ipm2_5 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string aqi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string primarypollutant { get; set; }
        /// <summary>
        /// 良
        /// </summary>
        public string quality { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string timepoint { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public AqiinfoModel aqiinfo { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<PositionItem> position { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAirQualityIndexModel
    {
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
        public string TimePoint { get; set; }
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
        public string CreateTime { get; set; }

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
