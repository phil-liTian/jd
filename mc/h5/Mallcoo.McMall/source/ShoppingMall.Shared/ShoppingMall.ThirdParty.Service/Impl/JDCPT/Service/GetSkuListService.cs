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
    /// 获取渠道商品列表
    /// </summary>
    public class GetSkuListService : JDCPTBaseService<JDCPTResponseBase<CPT_GetSkuListResponse>, CPT_GetSkuListRequest>
    {
        #region GetInstance
        private static Lazy<GetSkuListService> _instance = new Lazy<GetSkuListService>(() => new GetSkuListService());
        public static GetSkuListService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取渠道商品列表"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.ware.sku.getSkuList"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_GetSkuListRequest GetRequest(string scrollId, DateTime lastSyncTime, ThirdApiType thirdApiType) {
            ApiSkuListParam param = new ApiSkuListParam()
            {
                scrollId = scrollId,
                skuStatus = 1,//仅获取上架状态的数据
                pageSize = 100,//需要<=100
                startModified = lastSyncTime.ToString("yyyy-MM-dd HH:mm:ss"),
                orderBy = "modified:desc" //按修改时间正排
            };
            CPT_GetSkuListRequest request = new CPT_GetSkuListRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                apiSkuListParam = param
            };
            return request;
        }
    }
}
