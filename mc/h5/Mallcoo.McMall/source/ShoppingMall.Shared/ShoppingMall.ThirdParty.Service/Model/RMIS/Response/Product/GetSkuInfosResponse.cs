using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product
{
    /// <summary>
    /// 获取门店商品sku信息接口 回参DTO
    /// </summary>
    public class GetSkuInfosResponse : RMIS_BasePageResponseModel
    {
        public List<GetSkuInfos_Model> ReturnObject { get; set; }
    }
}
