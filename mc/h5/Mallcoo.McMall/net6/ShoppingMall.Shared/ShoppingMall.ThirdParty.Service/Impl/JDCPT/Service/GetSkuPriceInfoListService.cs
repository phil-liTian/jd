using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    /// <summary>
    /// 批量获取sku价格接口
    /// </summary>
    public class GetSkuPriceInfoListService : JDCPTBaseService<JDCPTResponseBase<CPT_GetSkuPriceInfoListResponse>, CPT_GetSkuPriceInfoListRequest>
    {
        #region GetInstance
        private static Lazy<GetSkuPriceInfoListService> _instance = new Lazy<GetSkuPriceInfoListService>(() => new GetSkuPriceInfoListService());
        public static GetSkuPriceInfoListService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get =>  "批量获取sku价格"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.ware.price.getSkuPriceInfoList"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_GetSkuPriceInfoListRequest GetRequest(List<string> skuIds, ThirdApiType thirdApiType) {
            ApiSkuPriceInfoParam param = new ApiSkuPriceInfoParam()
            {
                skuIdSet = skuIds
            };

            CPT_GetSkuPriceInfoListRequest request = new CPT_GetSkuPriceInfoListRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                skuPriceInfoParam = param
            };
            return request;
        }
    }
}
