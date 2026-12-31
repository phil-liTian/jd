using ShoppingMall.ThirdParty.Service.Model.RMIS.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return
{
    /// <summary>
    ///出入库 请求入参DTO
    /// </summary>
    public class RMIS_INOUT_STORERequest : BaseRequest
    {
        /// <summary>
        /// 1. 出库时，传入增加销售订单接口中的oid
        /// 2. 入库时，传入增加销售退单接口中的rid
        /// </summary>
        public string sid { get; set; }
    }
}
