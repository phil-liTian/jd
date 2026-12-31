using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 运费查询接口 - 入参
    /// </summary>
    public class FreightQueryRequest : BaseRequest
    {
        /// <summary>
        /// sku列表
        /// </summary>
        public List<Sku> skus { get; set; }

        /// <summary>
        /// 商品组编码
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

    public class Sku
    {
        /// <summary>
        /// skuID
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 认购数量
        /// </summary>
        public int num { get; set; }
    }

    /// <summary>
    /// 运费查询接口 - 回参
    /// </summary>
    public class FreightQueryResponse
    {
        /// <summary>
        /// 运费
        /// </summary>
        public decimal freight { get; set; }

        /// <summary>
        /// 基础运费
        /// </summary>
        public decimal baseFright { get; set; }

        /// <summary>
        /// 偏远运费
        /// </summary>
        public decimal remoteRegionFreight { get; set; }

        ///// <summary>
        ///// 需收偏远运费的sku集合
        ///// </summary>
        
        //public List<string> remoteSkus { get; set; }
    }
    
}
