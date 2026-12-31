using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2.ViewModel
{
    /// <summary>
    /// 样式4存储的数据Model
    /// </summary>
    public class NaviStyle4Model
    {
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 商场信息
        /// </summary>
        public List<NaviStyle4MallModel> Mall { get; set; }
    }

    /// <summary>
    /// 存储的商场数据
    /// </summary>
    public class NaviStyle4MallModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 坐标
        /// </summary>
        public NaviStyle4LocModel Location { get; set; }
        /// <summary>
        /// 详细地址【市区+详细】
        /// </summary>
        public string MallAddress { get; set; }

    }

    /// <summary>
    /// 经纬度
    /// </summary>
    public class NaviStyle4LocModel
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

    /// <summary>
    /// 侧边栏样式3去掉经纬度
    /// </summary>
    public class NaviStyle4ModelV2
    {

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 商场信息
        /// </summary>
        public List<NaviStyle4MallModelV2> Mall { get; set; }
    }

    public class NaviStyle4MallModelV2
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }

}
