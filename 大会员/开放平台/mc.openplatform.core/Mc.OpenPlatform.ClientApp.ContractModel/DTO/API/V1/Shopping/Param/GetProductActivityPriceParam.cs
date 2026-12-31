using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param
{
    /// <summary>
    /// 获取商品营销活动价格接口入参
    /// </summary>
    public class GetProductActivityPriceParam
    {
        /// <summary>
        /// 获取商品Id 集合
        /// </summary>
        public List<long> ProductIds { get; set; }

        public GetProductActivityPriceParam() {
            ProductIds = new List<long>();
        }

    }
}
