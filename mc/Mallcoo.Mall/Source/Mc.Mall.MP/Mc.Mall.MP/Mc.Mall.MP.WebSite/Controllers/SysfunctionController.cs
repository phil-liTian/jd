using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Models;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class SysfunctionController : BaseController
    {

        #region 仓储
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

        #region 通用系统功能控件

        public ActionResult TestCommonSysfunction()
        {
            return View();
        }

        public ActionResult CommonSysfunction(long mallID)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysFuncOptionList(new Service.ContractModel.GetSysFuncOptionListRequest() { MallID = mallID });
            var optionList = (res != null && res.Data != null ? res.Data : new List<Service.ContractModel.SysFuncOptionVM>()); //SysfuncBusiness.GetSysFuncOptionList();
            ViewBag.optionList = optionList;
            return View();
        }

        /// <summary>
        /// 保存系统功能
        /// </summary>
        /// <param name="updateList"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateSysfunctionRes(List<Service.ContractModel.SysfunctionResModel> updateList)
        {
            try
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(new Service.ContractModel.UpdateSysfunctionResRequest() { UpdateList = updateList });
                if (res != null && res.Code == (int)Code.CodeEnum.Success)
                {
                    return Json(new { success = true, err = "", data = res.Data });
                }
                else
                {
                    return Json(new { success = false, err = res.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 获取系统功能资源列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetSysfunctionResList(List<long> resIDList)
        {
            try
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionResList(new Service.ContractModel.GetSysfunctionResListRequest() { ResIDList = resIDList });
                if (res != null && res.Code == (int)Code.CodeEnum.Success)
                {
                    //按请求资源ID的次序返回结果
                    var list = new List<Service.ContractModel.SysfunctionResModel>();
                    if (res.Data != null && res.Data.Count > 0)
                    {
                        var resDict = res.Data.ToDictionary(k => k.ID);
                        foreach (var id in resIDList)
                        {
                            if (resDict.ContainsKey(id))
                            {
                                list.Add(resDict[id]);
                            }
                            else
                            {
                                list.Add(null);
                            }
                        }
                    }
                    return Json(new { success = true, err = "", data = list });
                }
                else
                {
                    return Json(new { success = false, err = res.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

        }

        /// <summary>
        /// 获取分类数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mSysfunction"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetSysfuncCategoryList(long mallID, MSysfunctionList mSysfunction)
        {
            try
            {
                var list = await SysfuncBusiness.GetSysfuncCategoryList(mallID, mSysfunction);//await cgRepo.GetList(mallID, usedForType, false);

                return Json(new { success = true, err = "", data = list.ToList() });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        /// <summary>
        /// 系统功能数据列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> SysfunctionListView(SysfunctionListViewRequest request)
        {
            long count = 0;
            var user = Identity.CMSUser;
            var viewName = string.Empty;
            string sf = "_id";
            string sd = "desc";
            bool isLuckDraw = false;
            bool isFun= false; //是否营销插件
            var funType = 1;
            Lottery.Enum.LotteryType lotterType = Lottery.Enum.LotteryType.DZP;
            switch (request.Type)
            {
                case MSysfunctionList.ActivityDetail://活动
                    var actType1 = PromotionUsedForType.Activity;
                    viewName = "PromotionListView";
                    ViewBag.usedForType = actType1;
                    ViewBag.PromotionList = await promotionRepo.GetList(actType1, request.MallID, Enum.Status.Normal, request.Keyword, sf, sd, request.PageIndex, request.PageSize);
                    count = await promotionRepo.GetCount(actType1, request.MallID, Enum.Status.Normal, request.Keyword);
                    break;
                case MSysfunctionList.PromotionDetail://优惠
                    var actType2 = PromotionUsedForType.Promotion;
                    viewName = "PromotionListView";
                    ViewBag.usedForType = actType2;
                    ViewBag.PromotionList = await promotionRepo.GetList(actType2, request.MallID, Enum.Status.Normal, request.Keyword, sf, sd, request.PageIndex, request.PageSize);
                    count = await promotionRepo.GetCount(actType2,  request.MallID, Enum.Status.Normal, request.Keyword);
                    break;
                case MSysfunctionList.MallGrouponDetail://团购
                    viewName = "TuanListView";
                    try
                    {
                        var CategoryResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Mc.Tuan.API.ContractModel.TuanList.GetCategoryList() { MallID =  request.MallID });
                        if (CategoryResult.Code == 1)
                        {
                            ViewBag.CategoryList = CategoryResult.Data;
                        }
                        var TuanResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new Tuan.API.ContractModel.TuanList.GetTuanList { MallID =  request.MallID, pageIndex = request.PageIndex, pageSize = request.PageSize, TuanName = request.Keyword,CategoryID= request.CategoryId, TuanType= request.DataType.HasValue?request.DataType.Value.ToString():null,ShowHide=request.ShowHide });
                        if (TuanResult.Code == 1)
                        {
                            ViewBag.TuanList = TuanResult.Data.Tuans;
                            count = TuanResult.Data.Count;
                        }
                    }
                    catch(Exception e)
                    {
                        throw e;
                    }

                    
                    break;
                case MSysfunctionList.ShopDetail://商户
                    viewName = "ShopListView";
                    ViewBag.ShopList = await shopRepo.GetList( request.MallID, null, null, (int)Enum.Status.Normal, null, "", null,null,"", request.Keyword, pageIndex: request.PageIndex, pageSize: request.PageSize);
                    count = await shopRepo.GetCount( request.MallID, null, null, (int)Enum.Status.Normal, null, "", null,null,"", request.Keyword);
                    break;
                case MSysfunctionList.CinemaDetail://影院
                    viewName = "ShopMovieListView";
                    ViewBag.ShopList = await shopRepo.GetList( request.MallID, (int)ShopType.Cinema, null, (int)Enum.Status.Normal, null, "", null,null,"", request.Keyword, pageIndex: request.PageIndex, pageSize: request.PageSize);
                    count = await shopRepo.GetCount(request.MallID, (int)ShopType.Cinema, null, (int)Enum.Status.Normal, null, "", null,null,"", request.Keyword);
                    break;
                case MSysfunctionList.LotteryDZP://抽奖--大转盘
                    isLuckDraw = true;
                    ViewBag.Title = "大转盘";
                    lotterType = Lottery.Enum.LotteryType.DZP;
                    break;

                case MSysfunctionList.LotteryGGL:
                    isLuckDraw = true;
                    ViewBag.Title = "刮刮乐";
                    lotterType = Lottery.Enum.LotteryType.GGL;
                    break;

                case MSysfunctionList.LotteryLHJ:
                    isLuckDraw = true;
                    ViewBag.Title = "老虎机";
                    lotterType = Lottery.Enum.LotteryType.LHJ;
                    break;

                case MSysfunctionList.LotteryYYY:
                    isLuckDraw = true;
                    ViewBag.Title = "摇一摇";
                    lotterType = Lottery.Enum.LotteryType.YYY;
                    break;

                case MSysfunctionList.ContentDetail://内容
                    break;

                case MSysfunctionList.GiftDetail://礼品详情
                    {
                        viewName = "GiftListView";
                        var result = await Mc.Gift.Client.APIClient.GetInstance.GetListV2Async(new Gift.ClientApp.Service.ContractModel.GiftListRequest
                        {
                            MallID = request.MallID,
                            Name = request.Keyword,
                            PageIndex = request.PageIndex,
                            PageSize = request.PageSize
                        });
                        if (result.Code == 1)
                        {
                            count = result.Count;
                            var list = result.Data.Select(t => new { t.ID, t.Name, t.GiftCategoryName, t.StockCount, t.GiftTypeName, t.PayTypeName, t.Bonus, t.PayMoney, t.ExpressTypeName, t.StatusName }).ToList();
                            ViewBag.CommonList = Newtonsoft.Json.JsonConvert.DeserializeObject(Newtonsoft.Json.JsonConvert.SerializeObject(list));
                        }
                    }
                    break;
                case MSysfunctionList.ProductDetail://商品详情
                    viewName = "ShoppingProductListView";
                    var products = GetShoppingProductList(request);
                    count = products.Count;
                    ViewBag.ProductList = products.Data;
                    break;
                case MSysfunctionList.Marketing_Rotary:
                    isFun = true;
                    ViewBag.Title = "幸运大转盘";
                    funType = 5;
                    break;
                case MSysfunctionList.Marketing_Shake:
                    isFun = true;
                    ViewBag.Title = "幸运摇一摇";
                    funType = 9;
                    break;
                case MSysfunctionList.Marketing_Scroll:
                    isFun = true;
                    ViewBag.Title = "幸运滚滚乐";
                    funType = 11;
                    break;
                case MSysfunctionList.Marketing_Scratch:
                    isFun = true;
                    ViewBag.Title = "幸运刮刮乐";
                    funType = 10;
                    break;
                default:
                    break;
            }
            if (isLuckDraw)//抽奖
            {
                viewName = "LotteryListView";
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
                    var res = await Mc.Lottery.Service.Client.APIClient.GetInstance.GetBasicInfoLottery(req);
                    ViewBag.List = res.Data.Item1;
                    count = res.Data.Item2;
                }
                catch
                {
                }
            }
            if (isFun)
            {
                viewName = "FunListView";
                var funParam = new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.LotteryListParam()
                {
                    LotteryType = funType,
                    LotteryName = request.Keyword,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    MallID = request.MallID
                };
                var funResult = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.GetLotteryList(funParam);
                if(funResult != null && funResult.Code ==1 && funResult.Data != null)
                {
                    ViewBag.List = funResult.Data.ListModel;
                    count = funResult.Data.count;
                }
            }
            if(request.Type == MSysfunctionList.WeChatCustomerIndex)
            {
                ViewBag.WeChatMallID = request.MallID;
                count = request.WechatTotalCount;
                ViewBag.WechatList = request.WechatCustomes;
               // 如果是企微
               viewName = "WechatCustomerList";
            }

            var pager = new Util.Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)count, request.JsFunc + "({0})");

            ViewBag.pager = pager;
            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;

            if (!string.IsNullOrEmpty(viewName))
            {
                return View(viewName);
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        public JsonResult GetSysfunctionUrl(long mallID, long resID)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
            {
                MallID = mallID,
                SysfunctionResID = resID
            });
            if (res.Code == (int)Code.CodeEnum.Success)
            {
                return Json(new { success = true, err = "", data = res.Data });
            }
            else
            {
                return Json(new { success = false, err = res.Message });
            }

        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        public JsonResult GetSysfunctionUrlByObj(Service.ContractModel.SysfunctionResModel resObj)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
            {
                MallID = resObj != null ? resObj.MallID : 0,
                SysResObj = resObj
            });
            if (res.Code == (int)Code.CodeEnum.Success)
            {
                return Json(new { success = true, err = "", data = res.Data });
            }
            else
            {
                return Json(new { success = false, err = res.Message });
            }

        }

        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="resID"></param>
        /// <returns></returns>
        public JsonResult GetSysfunctionUrlList(long mallID, List<long> resIDList)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new Service.ContractModel.GetSysfunctionUrlListRequest()
            {
                MallID = mallID,
                SysfunctionResIDList = resIDList
            });
            if (res.Code == (int)Code.CodeEnum.Success)
            {
                return Json(new { success = true, err = "", data = res.Data });
            }
            else
            {
                return Json(new { success = false, err = res.Message });
            }

        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private PageData<ShoppingProductListResponse> GetShoppingProductList(SysfunctionListViewRequest request)
        {
            try
            {
                string url = WebConfig.Shopping_Service+$"MallProductApi/GetProductList?_token={Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken()}";
                var param = new ShoppingProductListRequest
                {
                    MallID = request.MallID,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    ProductChannelId = request.ChannelID??0,
                    Keyword = request.Keyword,
                    ShopID = request.ShopID??0
                };
                var dataJson = JsonConvert.SerializeObject(param);
                var result = HttpClientUtil.Post<ApiResult<PageData<ShoppingProductListResponse>>>(url, dataJson);
                if (result.Code != 1)
                {
                    throw new Exception("接口调用失败");
                }
                return result.Data;
            }
            catch (Exception e)
            {

                throw new Exception(e.Message);
            }

        }

        /// <summary>
        /// 获取商场下的商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetShopListByMallID(MallShopRequest request) {
            string url = WebConfig.Shopping_Service + $"MallShopApi/GetShopList?_token={Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken()}";
            try
            {
                var res = HttpClientUtil.Post<ApiResult<List<MallShopResponse>>>(url,JsonConvert.SerializeObject(request));
                if (res.Code != 1) {
                    return Json(new { success = false, err = "接口调用失败" });
                }
                return Json(new { success = true, err = "", data = res.Data });
            }
            catch (Exception e)
            {

                return Json(new { success = false, err = e.Message });
            }
        }
        /// <summary>
        /// 获取商场下的商品库
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetChannelListByMallID()
        {
            string url = WebConfig.Shopping_Service + $"MallProductApi/GetProductChangels?_token={Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken()}";
            try
            {
                var res = HttpClientUtil.Post<ApiResult<List<ProductChannelResponse>>>(url, "");
                if (res.Code != 1)
                {
                    return Json(new { success = false, err = "接口调用失败" });
                }
                return Json(new { success = true, err = "", data = res.Data });
            }
            catch (Exception e)
            {

                return Json(new { success = false, err = e.Message });
            }
        }

        #endregion

    }
}