using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    /// <summary>
    /// 获取库存状态
    /// </summary>
    public class QueryAreaStockService : JDCPTBaseService<CPT_QueryAreaStockStateResponse, CPT_QueryAreaStockStateRequest>
    {
        #region GetInstance
        private static Lazy<QueryAreaStockService> _instance = new Lazy<QueryAreaStockService>(() => new QueryAreaStockService());
        public static QueryAreaStockService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取库存状态"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.ware.stock.queryAreaStockState"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_QueryAreaStockStateRequest GetRequest(string specCode, ThirdApiType thirdApiType) {
            List<SkuQuantity> skuQuantityList = new List<SkuQuantity>() {
                new SkuQuantity
                {
                    quantity = 1,
                    skuId = Convert.ToInt64(specCode)
                }
            };

            AreaStockStateParam param = new AreaStockStateParam()
            {
                address = new Address()
                {
                    fullAddress = "上海市虹口区提篮桥来福士东塔8楼"
                },
                skuQuantityList = skuQuantityList
            };

            CPT_QueryAreaStockStateRequest request = new CPT_QueryAreaStockStateRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                stockStateParam = param
            };

            return request;
        }
    }
}
