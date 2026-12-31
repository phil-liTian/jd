using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 商品分销信息
    /// </summary>
    public class StoreDto
    {
        /// <summary>
        /// 门店名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 门店电话
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 门店地址
        /// </summary>
        public string address { get; set; }

        /// <summary>
        /// 门店详情地址
        /// </summary>
        public string detailed_address { get; set; }

        /// <summary>
        /// 门店省份编码id
        /// </summary>
        public string distribution_prce { get; set; }

        /// <summary>
        /// 门店市区编码id
        /// </summary>
        public string distribution_city { get; set; }

        /// <summary>
        /// 门店区域编码id
        /// </summary>
        public string distribution_area { get; set; }

        /// <summary>
        /// 门店省份
        /// </summary>
        public string distribution_prce_str { get; set; }

        /// <summary>
        /// 门店市区
        /// </summary>
        public string distribution_city_str { get; set; }

        /// <summary>
        /// 门店区域
        /// </summary>
        public string distribution_area_str { get; set; }

        /// <summary>
        /// 门店经纬度  经度
        /// </summary>
        public double? lat { get; set; }

        /// <summary>
        /// 门店经纬度  纬度
        /// </summary>
        public double? lng { get; set; }
    }
}
