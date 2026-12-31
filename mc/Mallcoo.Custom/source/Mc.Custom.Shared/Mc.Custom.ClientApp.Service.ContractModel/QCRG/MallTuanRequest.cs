using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.QCRG
{
    /// <summary>
    ///获取对应商场下的团购
    /// </summary>
    public class MallTuanRequest
    {
        /// <summary>
        /// 省
        /// </summary>
        public long? ProvinceID { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public long? CityID { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public long? DistrictID { get; set; }
        /// <summary>
        ///商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///  pageIndex
        /// </summary>
        public int pageIndex { get; set; } = 1;
        /// <summary>
        ///  pageSize
        /// </summary>
        public int pageSize { get; set; } = 10;
    }
}
