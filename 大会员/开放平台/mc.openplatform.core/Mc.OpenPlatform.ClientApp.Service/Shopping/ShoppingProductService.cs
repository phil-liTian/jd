using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using ShoppingMall.ContractModel.Product;

namespace Mc.OpenPlatform.ClientApp.Service.Shopping
{
    /// <summary>
    /// 电商 商品
    /// </summary>
    public class ShoppingProductService
    {

        /// <summary>
        /// 获取商品列表 单日87次
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetProductListModel>>> GetList(long mallId, GetProductListParam param)
        {
            var result = new APIResponse<List<GetProductListModel>>();
            var req = await ShoppingMall.Service.Client.APIClient.GetInstance.GetListForSumPriceLowest(new GetProductListRequest
            {
                MallId = mallId,
                CategoryId = param.CategoryId,
                PageIndex = param.PageIndex,
                PageSize = param.PageSize
            });
            if (req.Code != 1)
            {
                return ResponseBuilder.Create<List<GetProductListModel>>(ClientCode.Error, result.Message);
            }
            result.Code = 1;
            result.Data = req.Data?.Select(x => new GetProductListModel
            {
                ID = x.ID,
                Name = x.Name,
                Code = x.Code,
                MarketPrice = x.MarketPrice,
                SumPrice = x.SumPrice,
                Price = x.Price,
                Bonus = x.Bonus,
                Photo = x.Photo,
                PropertyValueIds = x.PropertyValueIds,
                PropertyValueNames = x.PropertyValueNames,
                SkuCode = x.SkuCode,
                HaveStock = x.HaveStock,
            }).ToList() ?? new List<GetProductListModel>();

            return result;
        }

        /// <summary>
        /// 获取商品详情接口，一年没有访问
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetProductDetailModel>> GetDetail(long mallId, GetProductDetailParam param)
        {
            var result = new APIResponse<GetProductDetailModel>();
            var req = await ShoppingMall.Service.Client.APIClient.GetInstance.GetDetailForSumPriceLowest(new GetDetailRequest
            {
                MallId = mallId,
                ProductId = param.ProductID,
            });
            if (req.Code != 1)
            {
                return ResponseBuilder.Create<GetProductDetailModel>(ClientCode.Error, result.Message);
            }
            result.Code = 1;
            result.Data = new GetProductDetailModel
            {
                ID = req.Data.ID,
                Name = req.Data.Name,
                Code = req.Data.Code,
                MarketPrice = req.Data.MarketPrice,
                SumPrice = req.Data.SumPrice,
                Price = req.Data.Price,
                Bonus = req.Data.Bonus,
                Photo = req.Data.Photo,
                PropertyValueIds = req.Data.PropertyValueIds,
                PropertyValueNames = req.Data.PropertyValueNames,
                SkuCode = req.Data.SkuCode,
                HaveStock = req.Data.HaveStock,
                Desc = req.Data.Desc
            };
            return result;
        }

        /// <summary>
        /// 获取商品详情 微信小程序 太阳码 一年没有访问
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetProductDetailQRCodeModel>> GetDetailQRCode(long mallId, GetProductDetailQRCodeParam param)
        {

            if (string.IsNullOrEmpty(param.AppID) || string.IsNullOrEmpty(param.PropertyValueIds) || param.ProductID < 0)
            {
                return ResponseBuilder.Create<GetProductDetailQRCodeModel>(ClientCode.ParamsError);
            }
            var result = new APIResponse<GetProductDetailQRCodeModel>();
            var req = await ShoppingMall.Service.Client.APIClient.GetInstance.GetWxShortCode(new GetWxShortCodeRequest
            {
                MallId = mallId,
                ProductId = param.ProductID,
                AppId = param.AppID,
                ChannelCode = param.ChannelCode,
                PropertyValueIds = param.PropertyValueIds
            });
            if (req.Code != 1)
            {
                return ResponseBuilder.Create<GetProductDetailQRCodeModel>(ClientCode.Error, result.Message);
            }
            result.Code = 1;
            result.Data = new GetProductDetailQRCodeModel
            {
                ImgUrl = req.Data?.ImgUrl ?? ""
            };

            return result;
        }

        /// <summary>
        /// 获取商品的 营销活动价格 一年没有访问
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetProductActivityPriceModel>>> GetActivityPrice(long mallId, GetProductActivityPriceParam param)
        {

            if (param.ProductIds == null || param.ProductIds.Count == 0)
            {
                return ResponseBuilder.Create<List<GetProductActivityPriceModel>>(ClientCode.ParamsError);
            }
            var result = new APIResponse<List<GetProductActivityPriceModel>>();
            var req = await ShoppingMall.Service.Client.APIClient.GetInstance.GetProductActivityPrice(new ShoppingMall.ContractModel.Product.GetActivityPriceRequest
            {
                MallId = mallId,
                ProductIds = param.ProductIds
            });
            if (req.Code != 1)
            {
                return ResponseBuilder.Create<List<GetProductActivityPriceModel>>(ClientCode.Error, result.Message);
            }
            result.Code = 1;
            result.Data = ConvertData(req.Data??new List<GetActivityPriceDTO>());
            return result;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<GetProductActivityPriceModel> ConvertData(List<GetActivityPriceDTO> list)
        {
            var data = new List<GetProductActivityPriceModel>();
            foreach (var item in list)
            {
                var info = new GetProductActivityPriceModel
                {
                    ProductId = item.ProductId
                };
                info.PriceList = item.PriceList?.Select(x => new ContractModel.DTO.API.V1.Shopping.Model.ProductPriceDTO
                {
                    PropertyValueIds=x.PropertyValueIds,
                    SumPrice=x.SumPrice,
                    Bonus=x.Bonus,
                    Price=x.Price,
                    Type=(int)x.Type,
                    OrlSumPrice=x.OrlSumPrice
                }).ToList()??new List<ContractModel.DTO.API.V1.Shopping.Model.ProductPriceDTO>();
                info.JoinTypeList = item.JoinTypeList?.Select(x => (int)x.PromotionType).ToList() ?? new List<int>();
                data.Add(info);
            }
            return data;
        }
    }
}
