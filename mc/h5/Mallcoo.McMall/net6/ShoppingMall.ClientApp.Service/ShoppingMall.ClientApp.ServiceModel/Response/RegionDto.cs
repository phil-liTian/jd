using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{

    /// <summary>
    /// 省市区 dto
    /// </summary>
    public class RegionDto
    {
        /// <summary>
        /// 省份
        /// </summary>
        public string Prce { get; set; }

        /// <summary>
        /// 市区
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 省份Id
        /// </summary>
        public int PrceId { get; set; }

        /// <summary>
        /// 市区Id
        /// </summary>
        public int CityId { get; set; }

        /// <summary>
        /// 区域Id
        /// </summary>
        public int AreaId { get; set; }
    }
}
