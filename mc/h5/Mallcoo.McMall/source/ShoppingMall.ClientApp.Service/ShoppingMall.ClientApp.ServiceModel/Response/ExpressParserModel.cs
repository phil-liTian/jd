using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 地址自动识别接口
    /// </summary>
    public class ExpressParserModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public RegionSModel Province { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public RegionSModel City { get; set; }


        /// <summary>
        /// 区
        /// </summary>
        public RegionSModel Area { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

        public ExpressParserModel() {
            Province = new RegionSModel();
            City = new RegionSModel();
            Area = new RegionSModel();
        }
    }

  
}
