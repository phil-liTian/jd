using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.GIS
{
    /// <summary>
    /// 根据经纬度获取省市区信息
    /// </summary>
    public class GetLocatDto
    {
        /// <summary>
        /// 国家代码（ISO3166标准3位数字码）
        /// </summary>
        public string NationCode { get; set; }
        /// <summary>
        /// 行政区划代码
        /// </summary>
        public string AdCode { get; set; }
        /// <summary>
        /// 城市代码，由国家码+行政区划代码（提出城市级别）组合而来，总共为9位
        /// </summary>
        public string City_Code { get; set; }
        /// <summary>
        /// 行政区划名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 国家
        /// </summary>
        public string Nation { get; set; }
        /// <summary>
        /// 省 / 直辖市
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 市 / 地级区 及同级行政区划
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 区 / 县级市 及同级行政区划
        /// </summary>
        public string District { get; set; }
    }
}
