using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 库存查询接口 - 入参
    /// </summary>
    public class StockQueryRequest : BaseRequest
    {
        public List<Sku> skus { get; set; }
       
        /// <summary>
        /// 商品组编号
        /// </summary>
        public long groupCode { get; set; }

        public int province { get; set; }

        public int city { get; set; }

        public int county { get; set; }

        public int town { get; set; }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }

    /// <summary>
    /// 库存查询接口 - 回参
    /// </summary>
    public class StockQueryResponse
    {
        /// <summary>
        /// skuId
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 是否有库存
        /// </summary>
        public bool haveStock { get; set; }
    }
}
