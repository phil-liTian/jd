using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 侧边栏配置商场信息
    /// </summary>
    public class PageLocation
    {
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 商场信息
        /// </summary>
        public List<MallLocation> Mall { get; set; }
    }

    /// <summary>
    /// 商场定位信息
    /// </summary>
    public class MallLocation
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 定位
        /// </summary>
        public LocationModel Location { get; set; }
        /// <summary>
        /// 是否展示【侧边栏是否有配置，侧边栏商场可能未配置当前商场】
        /// </summary>
        public bool IsShow { get; set; } = true;

    }
    /// <summary>
    /// 定位信息
    /// </summary>
    public class LocationModel
    {
        /// <summary>
        ///经度
        /// </summary>
        public double Longitude;

        /// <summary>
        ///纬度
        /// </summary>
        public double Latitude;
    }
}
