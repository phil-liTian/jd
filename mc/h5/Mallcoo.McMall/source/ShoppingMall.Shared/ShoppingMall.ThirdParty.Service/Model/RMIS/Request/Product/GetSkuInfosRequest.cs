using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product
{
    /// <summary>
    /// 获取门店商品SKU信息接口 入参DTO
    /// </summary>
    public class GetSkuInfosRequest
    {
        public bool IsNotPage { get; set; }

        public int CurrentPage { get; set; }

        public int PageSize { get; set; }

        public Tag Tag { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetSkuInfosRequest()
        {
            IsNotPage = false;
            CurrentPage = 1;
            PageSize = 100;
        }
    }
}
