using ShoppingMall.Enum;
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
    /// 获取兄弟sku列表
    /// </summary>
    public class GetBrotherListService : JDCPTBaseService<JDCPTResponseBase<List<CPT_GetBrotherListResponse>>, CPT_GetBrotherListRequest>
    {
        #region GetInstance
        private static Lazy<GetBrotherListService> _instance = new Lazy<GetBrotherListService>(() => new GetBrotherListService());
        public static GetBrotherListService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取兄弟sku列表"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.ware.sku.getBrotherList"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_GetBrotherListRequest GetRequest(List<string> skuIds, ThirdApiType thirdApiType) {
            ApiBrotherListParam param = new ApiBrotherListParam()
            {
                skuIdSet = skuIds
            };

            CPT_GetBrotherListRequest request = new CPT_GetBrotherListRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                apiBrotherListParam = param
            };
            return request;
        }
    }
}
