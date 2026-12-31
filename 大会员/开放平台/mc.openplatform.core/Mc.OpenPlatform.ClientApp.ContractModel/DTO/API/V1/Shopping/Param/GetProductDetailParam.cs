using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param
{
    /// <summary>
    /// 获取商品详情接口入参
    /// </summary>
    public class GetProductDetailParam
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
    }
}
