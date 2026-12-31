using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product
{
    /// <summary>
    /// 查询商品库存信息 接口入参DTO
    /// </summary>
    public class GetProductStoreRequest
    {
        /// <summary>
        /// 机构编码
        /// </summary>
        public string strStoreId { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string strGcode { get; set; }

        /// <summary>
        /// 商品品类
        /// </summary>
        public string strCcode { get; set; }

        /// <summary>
        /// 商品品牌
        /// </summary>
        public string strBrand { get; set; }
    }
}
