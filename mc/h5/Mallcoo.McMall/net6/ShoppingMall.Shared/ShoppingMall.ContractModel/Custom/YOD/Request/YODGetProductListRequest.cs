using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 酉无忌分销新品首发接口入参
    /// </summary>
    public class YODGetProductListRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
