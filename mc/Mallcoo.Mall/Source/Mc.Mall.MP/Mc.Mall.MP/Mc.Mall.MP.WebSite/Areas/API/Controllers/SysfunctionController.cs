using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.ViewModel;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using Mc.Mall.MP.WebSite.Areas.API.Model.DTO;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.Entity;
using Mc.Mall.MP.WebSite.Areas.API.Model;
using Mc.Tuan.API.ContractModel.Dto;
using Newtonsoft.Json;
using Mc.Mall.Service.ContractModel;
using System.Web.Http;
using Mc.Mall.MP.WebSite.Areas.API.Filters;
using Mc.Mall.Code;
using NPOI.SS.Formula.Functions;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Areas.API.Controllers
{
    [TracingLog]
    [EnableCors]
    public class SysfunctionController : ApiController
    {
        #region
        private PromotionRepo promotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        #endregion

        [System.Web.Http.HttpPost]
        public APIResponse<List<Service.ContractModel.SysFuncOptionVM>> CommonSysfunction(SysfunctionRequest request)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysFuncOptionList(new Service.ContractModel.GetSysFuncOptionListRequest() { MallID = request.MallID });
            var optionList = (res != null && res.Data != null ? res.Data : new List<Service.ContractModel.SysFuncOptionVM>()); //SysfuncBusiness.GetSysFuncOptionList();

            return ResponseBuilder.Success<List<Service.ContractModel.SysFuncOptionVM>>(optionList);
        }

        /// <summary>
        /// 保存系统功能
        /// </summary>
        /// <param name="updateList"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<List<long>> UpdateSysfunctionRes(SysfunctionRequest request)
        {
            try
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(new Service.ContractModel.UpdateSysfunctionResRequest() { UpdateList = request.updateList });
                if (res != null && res.Code == 1)
                {
                    return ResponseBuilder.Success<List<long>>(res.Data);
                }
                else
                {
                    return ResponseBuilder.Fail<List<long>>(res.Data);
                }
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Fail<List<long>>(ex.Message);
            }
        }


        /// <summary>
        /// 获取系统功能资源列表
        /// </summary>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<List<SysfunctionMpModel>> GetSysfunctionResList(SysfunctionRequest request )
        {
            try
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Service.ContractModel.GetSysfunctionResListRequest() { ResIDList = request.resIDList });
                if (res != null && res.Code == 1)
                {
                    //按请求资源ID的次序返回结果
                    var list = new List<SysfunctionMpModel>();
                    if (res.Data != null && res.Data.Count > 0)
                    {
                        var resDict = res.Data.ToDictionary(k => k.ID);
                        foreach (var id in request.resIDList)
                        {
                            if (resDict.ContainsKey(id))
                            {
                       
                                var model = Mc.Util.ModelConverter.ConvertObject<SysfunctionResModel, SysfunctionMpModel>((resDict[id]));
                                model.OptionTypeName = model.OptionType >0 ?model.OptionType.GetDesc():"";
                                model.OptionLevel1Name = model.OptionLevel1.HasValue ? model.OptionLevel1.GetDesc():"";
                                model.OptionLevel2Name = model.OptionLevel2.HasValue ? model.OptionLevel2.GetDesc() : "";

                                list.Add(model);
                            }
                            else
                            {
                                list.Add(null);
                            }
                        }
                    }
                    return ResponseBuilder.Success<List<SysfunctionMpModel>>(list);
                }
                else
                {
                    return ResponseBuilder.Fail<List<SysfunctionMpModel>>(res.Message);
                }
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Fail<List<SysfunctionMpModel>>(ex.Message);
            }

        }


        /// <summary>
        /// 获取分类数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mSysfunction"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<List<SysfuncCategoryVM>>> GetSysfuncCategoryList(SysfunctionRequest request)
        {
            try
            {
                var list = await SysfuncBusiness.GetSysfuncCategoryList(request.MallID, request.mSysfunction);//await cgRepo.GetList(mallID, usedForType, false);

                return ResponseBuilder.Success<List<SysfuncCategoryVM>>(list);
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Fail<List<SysfuncCategoryVM>>(ex.Message);
            }
        }


        /// <summary>
        /// 系统功能数据列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public async Task<APIResponse<BasePageModel<object>>> SysfunctionList(SysfunctionListViewRequest request)
        {
            var res = new BasePageModel<object>();
            switch (request.Type)
            {
                case MSysfunctionList.ActivityDetail://活动
                    var actType1 = PromotionUsedForType.Activity;
                    var a = await GetPromotionList(request, actType1);
                    return a;

                case MSysfunctionList.PromotionDetail://优惠
                    var actType2 = PromotionUsedForType.Promotion;
                    return await GetPromotionList(request, actType2);

                case MSysfunctionList.MallGrouponDetail://团购
                    return await GetTuanList(request);

                case MSysfunctionList.ShopDetail://商户
                    return await GetShopList(request, null);

                case MSysfunctionList.CinemaDetail://影院
                    return await GetShopList(request, (int)ShopType.Cinema);

                case MSysfunctionList.LotteryDZP://抽奖--大转盘
                    return await GetLotteryList(request, Lottery.Enum.LotteryType.DZP);

                case MSysfunctionList.LotteryGGL:
                    return await GetLotteryList(request, Lottery.Enum.LotteryType.GGL);

                case MSysfunctionList.LotteryLHJ:
                    return await GetLotteryList(request, Lottery.Enum.LotteryType.LHJ);

                case MSysfunctionList.LotteryYYY:
                    return await GetLotteryList(request, Lottery.Enum.LotteryType.YYY);

                case MSysfunctionList.ContentDetail://内容
                    break;

                case MSysfunctionList.GiftDetail://礼品详情
                    return await GetGiftList(request);

                case MSysfunctionList.ProductDetail://商品详情
                    return GetShoppingProductList(request);
                case MSysfunctionList.Marketing_Rotary:
                case MSysfunctionList.Marketing_Shake:
                case MSysfunctionList.Marketing_Scroll:
                case MSysfunctionList.Marketing_Scratch:
                    return await GetMarketingList(request);
                default:
                    break;
            }

            return ResponseBuilder.Fail<BasePageModel<object>>("该类型不存在");
        }

        private async Task<APIResponse<BasePageModel<object>>> GetMarketingList(SysfunctionListViewRequest request)
        {
            int funType = 5;
            switch (request.Type)
            {
                case MSysfunctionList.Marketing_Rotary:
                    funType = 5;
                    break;
                case MSysfunctionList.Marketing_Shake:
                    funType = 9;
                    break;
                case MSysfunctionList.Marketing_Scroll:
                    funType = 11;
                    break;
                case MSysfunctionList.Marketing_Scratch:
                    funType = 10;
                    break;
            }
            var funParam = new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.LotteryListParam()
            {
                LotteryType = funType,
                LotteryName = request.Keyword,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                MallID = request.MallID
            };
            var res = new BasePageModel<object>();
            try
            {
                var funResult = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.GetLotteryList(funParam);
                if (funResult != null && funResult.Code == 1 && funResult.Data != null)
                {
                    res.DataList = funResult.Data.ListModel;
                    res.TotalCount = funResult.Data.count;
                }
                else
                {
                    throw new Exception("接口调用失败");
                }
            }
            catch (Exception e)
            {
                return ResponseBuilder.Fail<BasePageModel<object>>(e.Message);
            }

            return ResponseBuilder.Create<BasePageModel<object>>(Code.ClientCode.Success, res);
        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<SysfunctionModel> GetSysfunctionUrl(SysfunctionRequest request)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
            {
                MallID = request.MallID,
                SysfunctionResID = request.resID
            });
            if (res.Code == 1)
            {
                return ResponseBuilder.Success<SysfunctionModel>(res.Data);
            }
            else
            {
                return ResponseBuilder.Fail<SysfunctionModel>(res.Message);
            }

        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<SysfunctionModel> GetSysfunctionUrlByObj(SysfunctionRequest request )
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
            {
                MallID = request.resObj != null ? request.resObj.MallID : 0,
                SysResObj = request.resObj
            });
            if (res.Code == 1)
            {
                return ResponseBuilder.Success<SysfunctionModel>(res.Data);
            }
            else
            {
                return ResponseBuilder.Fail<SysfunctionModel>(res.Message);
            }

        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<List<SysfunctionModel>> GetSysfunctionUrlList(SysfunctionRequest request)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Service.ContractModel.GetSysfunctionUrlListRequest()
            {
                MallID = request.MallID,
                SysfunctionResIDList = request.resIDList
            });
            if (res.Code == 1)
            {
                return ResponseBuilder.Success<List<SysfunctionModel>>(res.Data);
            }
            else
            {
                return ResponseBuilder.Fail<List<SysfunctionModel>>(res.Message);
            }

        }


        /// <summary>
        /// 获取商场下的商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<List<MallShopResponse>> GetShopListByMallID(MallShopRequest request)
        {
            string url = WebConfig.Shopping_Service + $"MallShopApi/GetShopList?_token={Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken()}";
            try
            {
                var res = HttpClientUtil.Post<ApiResult<List<MallShopResponse>>>(url, JsonConvert.SerializeObject(request));
                if (res.Code != 1)
                {
                    return ResponseBuilder.Fail<List<MallShopResponse>>(res.Message);
                }
                return ResponseBuilder.Success<List<MallShopResponse>>(res.Data);
            }
            catch (Exception e)
            {

                return ResponseBuilder.Fail<List<MallShopResponse>>(e.Message);
            }
        }
        /// <summary>
        /// 获取商场下的商品库
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        public APIResponse<List<ProductChannelResponse>> GetChannelListByMallID()
        {
            string url = WebConfig.Shopping_Service + $"MallProductApi/GetProductChangels?_token={Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken()}";
            try
            {
                var res = HttpClientUtil.Post<ApiResult<List<ProductChannelResponse>>>(url, "");
                if (res.Code != 1)
                {
                    return ResponseBuilder.Fail<List<ProductChannelResponse>>(res.Message);
                }
                return ResponseBuilder.Success<List<ProductChannelResponse>>(res.Data);
            }
            catch (Exception e)
            {
                return ResponseBuilder.Fail<List<ProductChannelResponse>>(e.Message);
            }
        }

        #region 方法抽出来
        /// <summary>
        /// 获取活动优惠数据
        /// </summary>
        /// <param name="usedForType"></param>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<APIResponse<BasePageModel<object>>> GetPromotionList(SysfunctionListViewRequest request, PromotionUsedForType actType)
        {
            var res = new BasePageModel<object>();
            string sf = "_id";
            string sd = "desc";
            var list = await promotionRepo.GetList(actType, request.MallID, Enum.Status.Normal, request.Keyword, sf, sd, request.PageIndex, request.PageSize);

            var promotionList = ModelConvertJson.ConvertModel<List<Promotion>, List<PromotionModel>>(list);
            var count = await promotionRepo.GetCount(actType, request.MallID, Enum.Status.Normal, request.Keyword);

            res.DataList = promotionList;
            res.TotalCount = count;

            return ResponseBuilder.Create<BasePageModel<object>>(Code.ClientCode.Success, res);

        }

        /// <summary>
        /// 获取团购列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<BasePageModel<object>>> GetTuanList(SysfunctionListViewRequest request)
        {
            var res = new BasePageModel<object>();

            try
            {
                var categoryList = new List<CategoryDto>();
                var CategoryResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Mc.Tuan.API.ContractModel.TuanList.GetCategoryList() { MallID = request.MallID });
                if (CategoryResult.Code == 1)
                {
                    categoryList = CategoryResult.Data;
                }
                var TuanResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new Tuan.API.ContractModel.TuanList.GetTuanList { 
                    MallID = request.MallID, 
                    pageIndex = request.PageIndex, 
                    pageSize = request.PageSize, 
                    TuanName = request.Keyword,
                    CategoryID = request.CategoryId, 
                    TuanType = request.DataType.HasValue? request.DataType.Value.ToString():null,
                    ShowHide = request.ShowHide
                });
                if (TuanResult.Code == 1)
                {
                    var tuanList = new List<TuanModel>();
                    if (TuanResult.Data.Tuans != null && TuanResult.Data.Tuans.Count > 0)
                    {
                        foreach (var item in TuanResult.Data.Tuans)
                        {
                            var tuanTypeDesc = "";
                            switch((int)item.Type)
                            {
                                case 1:
                                    tuanTypeDesc = "团购";
                                    break;
                                case 2:
                                    tuanTypeDesc = "拼团";
                                    break;
                                case 3:
                                    tuanTypeDesc = "秒杀";
                                    break;
                                default:
                                    break;
                            }
                            var model = new TuanModel()
                            {
                                ID = item.ID,
                                Name = item.Name,
                                CategoryName = categoryList.Where(x => x.Id == item.CategoryId).Select(x => x.Name).FirstOrDefault(),
                                //Type = item.Type == Mc.Tuan.Enum.TuanType.Common ? "团购" : item.Type == Mc.Tuan.Enum.TuanType.Flash ? "秒杀" : "",
                                Type=tuanTypeDesc,
                                Price = item.Price,
                                Stock = item.Stock,
                                StartTime = item.ShowBeginTime,
                                EndTime = item.ShowEndTime,
                                UpdateTime = item.UpdateTime,
                                Updator = item.Updator,
                                Status = item.Status,
                                ShelfStatus = item.ShelfStatus
                            };
                            tuanList.Add(model);
                        }
                    }
                    res.DataList = tuanList;
                    res.TotalCount = TuanResult.Data.Count;
                }
            }
            catch (Exception e)
            {
                return ResponseBuilder.Fail<BasePageModel<object>>(res,e.Message);
            }
            return ResponseBuilder.Success<BasePageModel<object>>(res);
        }

        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<BasePageModel<object>>> GetShopList(SysfunctionListViewRequest request, int? shopType)
        {
            var res = new BasePageModel<object>();

            var list = await shopRepo.GetList(request.MallID, shopType, null, (int)Enum.Status.Normal, null, "", null, null, "", request.Keyword, pageIndex: request.PageIndex, pageSize: request.PageSize);
            var count = await shopRepo.GetCount(request.MallID, shopType, null, (int)Enum.Status.Normal, null, "", null, null, "", request.Keyword);
            var shopList = ModelConvertJson.ConvertModel<List<Shop>, List<ShopModel>>(list);

            res.DataList = shopList;
            res.TotalCount = count;

            return ResponseBuilder.Create<BasePageModel<object>>(Code.ClientCode.Success, res);
        }

        /// <summary>
        /// 获取抽奖列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="lotterType"></param>
        /// <returns></returns>
        public async Task<APIResponse<BasePageModel<object>>> GetLotteryList(SysfunctionListViewRequest request, Lottery.Enum.LotteryType lotterType)
        {
            var res = new BasePageModel<object>();
            res.TotalCount = 0;
            string sf = "_id";
            string sd = "desc";
            try
            {
                var req = new Lottery.ContractModel.GetBasicInformationLotteryParam()
                {
                    mallID = request.MallID,
                    Name = request.Keyword,
                    Type = lotterType,
                    pageIndex = request.PageIndex,
                    pageSize = request.PageSize,
                    sf = sf,
                    sd = sd
                };
                var lotteryList = new List<LotteryInfoModel>();
                var lotteryResult = await Mc.Lottery.Service.Client.APIClient.GetInstance.GetBasicInfoLottery(req);
                if (lotteryResult.Data!=null && lotteryResult.Data.Item1!=null && lotteryResult.Data.Item1.Count>0) 
                {
                    foreach (var item in lotteryResult.Data.Item1)
                    {
                        var model = new LotteryInfoModel() 
                        {
                            ID = item.ID,
                            Name = item.Name,
                            Type = item.TypeStr,
                            StartTime = item.DisplayTimeBegin,
                            EndTime = item.DisplayTimeEnd,
                            Status = item.Status
                        };
                        lotteryList.Add(model);
                    }
                    res.TotalCount = lotteryResult.Data.Item2;
                }

                res.DataList = lotteryList;

            }
            catch(Exception e)
            {
                return ResponseBuilder.Fail<BasePageModel<object>>(e.Message);
            }

            return ResponseBuilder.Create<BasePageModel<object>>(Code.ClientCode.Success, res);
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<BasePageModel<object>>> GetGiftList(SysfunctionListViewRequest request)
        {
            var res = new BasePageModel<object>();
            try
            {
                var result = await Mc.Gift.Client.APIClient.GetInstance.GetListV2Async(new Gift.ClientApp.Service.ContractModel.GiftListRequest
                {
                    MallID = request.MallID,
                    Name = request.Keyword,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                });
                if (result.Code == 1)
                {
                    var giftList = ModelConvertJson.ConvertModel<List<Mc.Gift.ClientApp.Service.ContractModel.GiftModel>, List<GiftModel>>(result.Data);

                    res.DataList = giftList;
                    res.TotalCount = result.Count;
                }

            }
            catch (Exception e)
            {
                return ResponseBuilder.Fail<BasePageModel<object>>(e.Message);
            }

            return ResponseBuilder.Create<BasePageModel<object>>(Code.ClientCode.Success, res);
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private APIResponse<BasePageModel<object>> GetShoppingProductList(SysfunctionListViewRequest request)
        {
            var res = new BasePageModel<object>();
            try
            {
                string url = WebConfig.Shopping_Service + $"MallProductApi/GetProductList?_token={Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken()}";
                var param = new ShoppingProductListRequest
                {
                    MallID = request.MallID,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    ProductChannelId = request.ChannelID ?? 0,
                    Keyword = request.Keyword,
                    ShopID = request.ShopID ?? 0
                };
                var dataJson = JsonConvert.SerializeObject(param);
                var result = HttpClientUtil.Post<ApiResult<PageData<ShoppingProductListResponse>>>(url, dataJson);
                if (result.Code != 1)
                {
                    throw new Exception("接口调用失败");
                }
                res.DataList = result.Data.Data;
                res.TotalCount = result.Data.Count;
            }
            catch (Exception e)
            {

                return ResponseBuilder.Fail<BasePageModel<object>>(e.Message);
            }

            return ResponseBuilder.Create<BasePageModel<object>>(Code.ClientCode.Success, res);

        }
    }
    #endregion

}