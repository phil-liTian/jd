using ShoppingMall.ClientApp.Business.ThirdProduct.Model;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.Enum;
using ShoppingMall.General;

namespace ShoppingMall.ClientApp.Business.ThirdProduct.Service
{
    public class JdVopHandle : IThirdProductHandle
    {
        #region GetInstance

        private static Lazy<JdVopHandle> _instance = new Lazy<JdVopHandle>(() => new JdVopHandle());
        public static JdVopHandle GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取接口类型
        /// </summary>
        /// <returns></returns>
        public ProductSource3TP GetType() {
            return ProductSource3TP.JDVOP;
        }

        /// <summary>
        /// 库存校验
        /// </summary>
        /// <param name="skuModel"></param>
        /// <param name="userAddress"></param>
        /// <returns></returns>
        public Result<List<CheckProductStockModel>> CheckSkuStock(List<CheckProductStockModel> skuModel, UserAddress userAddress) {
            var result = new Result<List<CheckProductStockModel>>();
            if (userAddress == null || skuModel.Count==0)
            {
                result.Data = skuModel;
                return result;
            }
            //商品信息集合
            List<SkuNumBaseGoodsReq> skuNumInfoList = new List<SkuNumBaseGoodsReq>();
            foreach (var item in skuModel)
            {
                skuNumInfoList.Add(new SkuNumBaseGoodsReq()
                {
                    skuNumber = item.SkuNum,
                    skuId = item.SkuCode
                });
            }
            //根据userAddress转换京东VOP需要的省市区ID
            string address = UserInfoUtil.GetDetailAddress(userAddress);
            JDVOPRpcResult<QueryAreaFourIdOpenRespModel> queryAreaIdResponse = JDVOPService.GetInstance.QueryAreaIdByDetailStr(0, address);
            if (!queryAreaIdResponse.Success
                 || queryAreaIdResponse.Result.ProvinceId <= 0
                 || queryAreaIdResponse.Result.CityId <= 0
                 || queryAreaIdResponse.Result.CountyId <= 0)
            {
                result.Code = CodeEnum.JDProductAddressFail;
                result.Message = "地址转换失败，请修改地址";
                return result;
            }
            AreaBaseInfoGoodsReq areaInfo = new AreaBaseInfoGoodsReq()
            {
                provinceId = queryAreaIdResponse.Result.ProvinceId,
                cityId = queryAreaIdResponse.Result.CityId,
                countyId = queryAreaIdResponse.Result.CountyId,
                townId = queryAreaIdResponse.Result.TownId,
            };

            // 商品可采校验
            JDVOPRpcResult<List<GetSkuCanSaleModel>> canSaleCheckResponse = JDVOPService.GetInstance.GetSkusAllSaleState(0, skuNumInfoList, areaInfo);
            if (!canSaleCheckResponse.Success)
            {
                result.Code = CodeEnum.VOP_SaleStateCheckFail;
                result.Message = "商品信息异常，请联系相关工作人员";
                return result;
            }
            var canNotPurchaseList = canSaleCheckResponse.Result.Where(x => x.CanPurchase == false).ToList();
            if (canNotPurchaseList.Count > 0)
            {
                result.Code = CodeEnum.VOP_SaleStateCheckFail;
                foreach (var item in canNotPurchaseList)
                {
                    var sku = skuModel.FirstOrDefault(x => x.SkuCode.Equals(item.SkuId));
                    sku.SkuNum = 0;
                }
                result.Message += " 已下架，请重新选择";
            }
            JDVOPRpcResult<List<GetNewStockByIdModel>> storeCheckResponse = JDVOPService.GetInstance.GetNewStockById(0, areaInfo, skuNumInfoList);
            if (!storeCheckResponse.Success)
            {
                result.Code = CodeEnum.VOP_StoreCheckFail;
                result.Message = "库存校验失败：" + storeCheckResponse.ResultMessage;
                return result;
            }
            var noStockSkus = storeCheckResponse.Result.Where(x => x.StockStateType == 34 || x.StockStateType == 99).ToList();

            if (noStockSkus.Count > 0)
            {
                foreach (var item in noStockSkus)
                {
                    var sku = skuModel.FirstOrDefault(x => x.SkuCode.Equals(item.SkuId));
                    sku.SkuNum = 0;
                }
            }
            result.Data = skuModel;
            return result;
        }
    }
}
