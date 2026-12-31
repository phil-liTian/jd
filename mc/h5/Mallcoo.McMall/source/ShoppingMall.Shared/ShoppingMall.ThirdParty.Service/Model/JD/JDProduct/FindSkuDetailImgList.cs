using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 商品详情图接口 - 入参
    /// </summary>
    public class FindSkuDetailImgListReqeust : BaseRequest
    {
        /// <summary>
        /// SKU ID
        /// </summary>
        public List<string> skuIds { get; set; }

        /// <summary>
        /// 商品组ID
        /// </summary>
        public string groupCode { get; set; }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (skuIds.Count<=0)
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
    public class FindSkuDetailImgListResponse
    {
        public string skuId { get; set; }

        public string mobileIntroduction { get; set; }

        public string pcIntroduction { get; set; }
    }

    public class MobileIntroduction
    {
        public string cssContent { get; set; }

        public string htmlContent { get; set; }

        public string jsContent { get; set; }

    }
}
