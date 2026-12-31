using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 商品详情接口 - 入参
    /// </summary>
    public class FindSkuInfoRequest: BaseRequest
    {
        /// <summary>
        /// SKU ID
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 商品组编码
        /// </summary>
        public string groupCode { get; set; }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (string.IsNullOrEmpty(skuId))
            {
                return false;
            }

            else if (string.IsNullOrEmpty(groupCode))
            {
                return false;
            }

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
    /// 商品详情接口 - 回参
    /// </summary>
    public class FindSkuInfoResponse
    {
        #region 基础字段

        public long skuId { get; set; }
        
        public string skuName { get; set; }

        public string spuId { get; set; }
        
        public string spuName { get; set; }

        public string mainImg { get; set; }

        public string skuPrice { get; set; }
        
        public string sellPoint { get; set; }
        
        public string saleUnit { get; set; }
        
        public string color { get; set; }

        public string colorSequence { get; set; }

        public string size { get; set; }

        public string sizeSequence { get; set; }

        public string specName { get; set; }

        public string specSequence { get; set; }

        public string distributionPrice { get; set; }

        public string suggestPrice { get; set; }

        /// <summary>
        /// 商品上下架状态 1：上架(可搜索，可购买)， 0：下架(可通过skuid搜索，不可购买)，2：可上架（可通过skuid搜索，不可购买），10：pop 删除（不可搜索，不可购买）
        /// </summary>
        public int saleStatus { get; set; }

        #endregion
        
        public SaleProperty saleProperty { get; set; }
    }

    /// <summary>
    /// 销售属性
    /// </summary>
    public class SaleProperty
    {
        /// <summary>
        /// 所有的size
        /// </summary>
        public List<string> size { get; set; }

        /// <summary>
        /// 所有的color
        /// </summary>
        public List<string> color { get; set; }

        public Dictionary<string, string> saleProp { get; set; }

        public Dictionary<string, List<string>> salePropSeq { get; set; }

        public SaleProperty()
        {
            size = new List<string>();
            color = new List<string>();
            saleProp = new Dictionary<string, string>();
            salePropSeq = new Dictionary<string, List<string>>();
        }
    }

}
