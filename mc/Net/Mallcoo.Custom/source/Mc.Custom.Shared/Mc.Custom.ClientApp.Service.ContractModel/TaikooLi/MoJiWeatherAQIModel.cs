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
    public class AqiModel
    {
        /// <summary>
        /// 上海市
        /// </summary>
        public string cityName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string co { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string coC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string no2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string no2C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string o3C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm10C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm25 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pm25C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pubtime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string rank { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string so2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string so2C { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string value { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CityModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int cityId { get; set; }
        /// <summary>
        /// 中国
        /// </summary>
        public string counname { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ianatimezone { get; set; }
        /// <summary>
        /// 上海市
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 上海市
        /// </summary>
        public string pname { get; set; }
        /// <summary>
        /// 上海市
        /// </summary>
        public string secondaryname { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string timezone { get; set; }
    }

    /// <summary>
    /// 墨迹天气AQI
    /// </summary>
    public class MoJiWeatherAQIModel
    {
        /// <summary>
        /// 
        /// </summary>
        public AqiModel aqi { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public CityModel city { get; set; }
    }
}
