using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 餐饮
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class RestaurantController : BaseApiController
    {
        private readonly RestaurantService rService;
        private readonly ShopService shopService;

        public RestaurantController(RestaurantService rService, ShopService shopService)
        {
            this.rService = rService;
            this.shopService = shopService;
        }

        #region 菜系列表
        [HttpPost]
        public async Task<CuisineListResponse> GetCuisineList(GetCuisineListRequest request)
        {
            var result = new CuisineListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await rService.GetCuisineList(request);
            return result;
        }
        #endregion

        #region 领号
        [HttpPost]
        [CheckUserToken]
        public async Task<TicketResponse> LineUp(GetTicketRequest request)
        {
            var result = new ClientApp.Service.ContractModel.TicketResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserID = UID;
            result = await rService.LineUp(request);
            return result;
        }
        #endregion

        #region 取消排号
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CancelLineUp(CancelTicketRequest request)
        {
            var result = new ClientApp.Service.ContractModel.ResponseModel<bool>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserID = UID;
            result = await rService.CancelLineUp(request);
            return result;
        }
        #endregion

        #region 排号列表
        [HttpPost]
        [CheckUserToken]
        public async Task<TicketListResponse> GetLineUpList(GetTicketListRequest request)
        {
            var result = new TicketListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            request.UserID = UID;
            result = await rService.GetLineUpList(request);
            return result;
        }
        #endregion

        #region 排号详情
        [HttpPost]
        public async Task<TicketDetailResponse> GetLineUpDetail(GetTicketDetailRequest request)
        {
            var result = new TicketDetailResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await rService.GetLineUpDetail(request);
            return result;
        }
        #endregion

        #region 商户排号情况
        [HttpPost]
        public async Task<MallQueueStatusModelResponse> GetLineStatusBatch(GetLineStatusRequest request)
        {
            var result = new MallQueueStatusModelResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.ShopIDList==null || request.ShopIDList.Count==0)
            {
                result.Code = CodeEnum.ShopNotNormal.GetValue();
                result.Message = "没有要查询的商户";
                return result;
            }
            result = await rService.GetLineStatusBatch(request.MallID, request.ShopIDList);
            return result;
        }
        #endregion

        #region 美食列表
        /// <summary>
        /// 美食列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetFoodListResponse> GetList(GetFoodListRequest request)
        {
            var result = new GetFoodListResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //获取菜系
            GetCuisineListRequest reqCate = new GetCuisineListRequest()
            {
                MallID = request.MallID
            };
            var resCate = await rService.GetCuisineList(reqCate);
            if (resCate.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resCate.Code;
                result.Message = resCate.Message;
                return result;
            }
            List<long> SubCateIDList = new List<long>();
            if (resCate.Data.Count > 0)
            {
                for (int i = 0; i < resCate.Data.Count; i++)
                {
                    SubCateIDList.Add(resCate.Data[i].SubCommercialTypeID);
                }
            }

            //获取美食列表
            request.CuisineList = SubCateIDList;
            var resFood = await shopService.GetFoodList(request);
            if (resFood.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resFood.Code;
                result.Message = resFood.Message;
                return result;
            }
            result.Data = resFood.Data;

            return result;
        }

        /// <summary>
        /// 美食搜索
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopListSearchResponse> GetListSearch(GetFoodListRequest request)
        {
            var result = new GetShopListSearchResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //获取shop
            GetFoodListRequest reqCate = new GetFoodListRequest()
            {
                MallID = request.MallID,
                Key = request.Key,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
            var resFood = await GetList(reqCate);
            if (resFood.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resFood.Code;
                result.Message = resFood.Message;
                return result;
            }
            var list = resFood.Data.FoodList;
            List<ShopSearchModel> shopCMList = new List<ShopSearchModel>();
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    var shopModel = ModelConverter.ConvertObject<FoodListModel, ShopSearchModel>(item);
                    shopCMList.Add(shopModel);
                }
                result.Data = shopCMList;
            }

            return result;
        }
        #endregion
    }
}
