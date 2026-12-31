using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 查询同类商品接口回参Model
    /// </summary>
    public class GetSimilarSkuGoodsModel
    {
        /// <summary>
        /// 维度
        /// </summary>
        public int Dim { get; set; }
        /// <summary>
        /// 	销售名称
        /// </summary>
        public string SaleName { get; set; }
        /// <summary>
        /// 商品销售标签 销售属性下可能只有一个标签，此种场景可以选择显示销售名称和标签，也可以不显示
        /// </summary>
        public Dictionary<string, SaleLabelSkuGoodsModel> SaleLabelMap { get; set; }
    }

    public class SaleLabelSkuGoodsModel
    {
        /// <summary>
        /// 标签图片地址
        /// </summary>
        public string ImagePath { get; set; }
        /// <summary>
        /// 	标签名称
        /// </summary>
        public string LabelName { get; set; }
        /// <summary>
        /// 前标签下的同类商品skuId
        /// </summary>
        public List<string> SkuIdSet { get; set; }
    }
}
