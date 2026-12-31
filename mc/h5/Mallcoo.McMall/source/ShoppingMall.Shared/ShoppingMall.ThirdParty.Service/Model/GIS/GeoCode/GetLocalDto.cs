using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.GIS
{
    /// <summary>
    /// 根据经纬度获取省市区信息
    /// </summary>
    public class GetLocalDto
    {
        /// <summary>
        /// 行政区划信息
        /// </summary>
        public AdInfo ad_info { get; set; }
    }

    /// <summary>
    /// 行政区划信息
    /// </summary>
    public class AdInfo
    {
        /// <summary>
        /// 国家代码（ISO3166标准3位数字码）
        /// </summary>
        public string nation_code { get; set; }
        /// <summary>
        /// 行政区划代码
        /// </summary>
        public string adcode { get; set; }
        /// <summary>
        /// 城市代码，由国家码+行政区划代码（提出城市级别）组合而来，总共为9位
        /// </summary>
        public string city_code { get; set; }
        /// <summary>
        /// 行政区划名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 国家
        /// </summary>
        public string nation { get; set; }
        /// <summary>
        /// 省 / 直辖市
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 市 / 地级区 及同级行政区划
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 区 / 县级市 及同级行政区划
        /// </summary>
        public string district { get; set; }
    }
}
