using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsSearchSkuRequest : JdRequestBase<VopGoodsSearchSkuResponse>
    {
        public string brandId { get; set; }

        public int? brandCollect { get; set; }

        public int? extAttrCollect { get; set; }

        public string keyword { get; set; }

        public string pageSize { get; set; }

        public int? priceCollect { get; set; }

        public int? useCacheStore { get; set; }

        public string maxPrice { get; set; }

        public string pageIndex { get; set; }

        public long? categoryId3 { get; set; }

        public long? categoryId1 { get; set; }

        public long? categoryId2 { get; set; }

        public int? needMergeSku { get; set; }

        public int? sortType { get; set; }

        public string minPrice { get; set; }

        public string areaIds { get; set; }

        public override string ApiName => "jingdong.vop.goods.searchSku";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("brandId", brandId);
            parameters.Add("brandCollect", brandCollect);
            parameters.Add("extAttrCollect", extAttrCollect);
            parameters.Add("keyword", keyword);
            parameters.Add("pageSize", pageSize);
            parameters.Add("priceCollect", priceCollect);
            parameters.Add("useCacheStore", useCacheStore);
            parameters.Add("maxPrice", maxPrice);
            parameters.Add("pageIndex", pageIndex);
            parameters.Add("categoryId3", categoryId3);
            parameters.Add("categoryId1", categoryId1);
            parameters.Add("categoryId2", categoryId2);
            parameters.Add("needMergeSku", needMergeSku);
            parameters.Add("sortType", sortType);
            parameters.Add("minPrice", minPrice);
            parameters.Add("areaIds", areaIds);
        }
    }
}
