using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 搜索商品接口返回model
    /// </summary>
    public class GoodsSearchModel
    {
        /// <summary>
        /// sku分页信息
        /// </summary>
        public SkuHitResultPagingModel SkuHitResultPaging { get; set; }
    }

    public class SkuHitResultPagingModel
    {
        public int PageIndex { get; set; }

        public int PageItemTotal { get; set; }

        public int PageSize { get; set; }

        public List<SkuHitSearchGoodsModel> Items { get; set; }
    }

    /// <summary>
    /// 搜索商品接口返回的 skuHitResultPaging
    /// </summary>
    public class SkuHitSearchGoodsModel
    {
        public string CategoryName3 { get; set; }
        public string CategoryName2 { get; set; }
        public string CategoryName1 { get; set; }
        public string ImageUrl { get; set; }
        public string SkuName { get; set; }
        public string SkuId { get; set; }
        public long CategoryId1 { get; set; }
        public long CategoryId2 { get; set; }
        public long CategoryId3 { get; set; }
        public string SpuId { get; set; }
        public string BrandName { get; set; }
        public long BrandId { get; set; }
        public string SynonymsWord { get; set; }
        public int SkuState { get; set; }
        public int Yn { get; set; }
    }
}

