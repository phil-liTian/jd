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
    /// 获取商品详情信息
    /// </summary>
    public class GetSkuDetailService : JDCPTBaseService<JDCPTResponseBase<List<CPT_GetSkuDetailResponse>>, CPT_GetSkuDetailRequest>
    {
        #region GetInstance
        private static Lazy<GetSkuDetailService> _instance = new Lazy<GetSkuDetailService>(() => new GetSkuDetailService());
        public static GetSkuDetailService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取商品详情信息"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.ware.sku.getSkuDetail"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_GetSkuDetailRequest GetRequest(List<string> codes, ThirdApiType thirdApiType)
        {
            SkuDetailParam param = new SkuDetailParam()
            {
                skuIdSet = codes,//多sku查询，如果有一个skuID是错误,的则不能返回其它成功的sku信息
                detailAssemblyType = 0
            };
            CPT_GetSkuDetailRequest request = new CPT_GetSkuDetailRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                skuDetailParam = param
            };

            return request;
        }
    }
}
