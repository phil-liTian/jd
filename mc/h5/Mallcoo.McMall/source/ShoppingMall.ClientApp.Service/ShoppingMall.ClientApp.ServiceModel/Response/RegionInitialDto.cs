using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{

    /// <summary>
    /// 按照首字母排序 省市集合
    /// </summary>
    public class RegionInitialDto
    {
        /// <summary>
        /// 首字母
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// 省市区数据
        /// </summary>
        public List<RegionDto> Regions { get; set; }

        public RegionInitialDto() {
            Regions = new List<RegionDto>();
        }
    }


}
