using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 获取商品组商品入参
    /// </summary>
    public class FindSkusByGroupCodeRequest:BaseRequest
    {

        /// <summary>
        /// 页码，默认1
        /// </summary>
        public int pageNo { get; set; }

        /// <summary>
        /// 分页大小，默认20，最大50
        /// </summary>
        public int pageSize { get; set; }
        
        /// <summary>
        /// 商品分组编码
        /// </summary>
        public string groupCode { get; set; }


        public FindSkusByGroupCodeRequest()
        {
            pageNo = 1;
            pageSize = 20;
        }

        /// <summary>
        /// 入参检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (string.IsNullOrEmpty(groupCode))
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
    /// 获取商品组商品回参
    /// </summary>
    public class FindSkusByGroupCodeResponse
    {
        /// <summary>
        /// 商品分组下商品总数
        /// </summary>
        public int totalCount { get; set; }

        /// <summary>
        /// 商品sku列表
        /// </summary>
        public List<skuItem> skuList { get; set; }
    }

    /// <summary>
    /// 商品sku
    /// </summary>
    public class skuItem
    {
        public string skuId { get; set; }
        
        public string skuName { get; set; }

        public string spuId { get; set; }
        
        public string spuName { get; set; }

        public string mainImg { get; set; }

        public string firstCategoryName{ get; set; }

        public string secondCategoryName { get; set; }

        public string thirdCategoryName { get; set; }

        /// <summary>
        /// 京东内部线上采购价格，可以理解成京东自己的成本价，猫酷忽略
        /// </summary>
        public string skuPrice { get; set; }

        public string suggestPrice { get; set; }

        /// <summary>
        /// 该价格对应到猫酷的成本价
        /// </summary>
        public string distributionPrice { get; set; }

        #region 猫酷返回字段

        public bool isImported { get; set; }

        #endregion
    }
}
