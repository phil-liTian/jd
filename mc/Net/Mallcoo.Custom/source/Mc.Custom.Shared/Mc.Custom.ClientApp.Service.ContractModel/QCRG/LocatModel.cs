using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.QCRG
{
    /// <summary>
    /// 逆地址解析
    /// </summary>
    public class LocatModel
    {
        /// <summary>
        /// 省
        /// </summary>
        public string ProvinceID { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string CityID { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string DistrictID { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string District { get; set; }
    }
}
