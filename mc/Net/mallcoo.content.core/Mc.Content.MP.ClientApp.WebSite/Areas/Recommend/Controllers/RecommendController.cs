using MallCoo.Framework.MongoDB;
using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.ClientApp.WebSite.Models;
using Mc.Content.MP.ClientApp.WebSite.Util;
using Mc.Content.MP.Repository;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Recommend.Controllers
{
    [Area("Recommend")]
    public class RecommendController : BaseController
    {
        private static RecommendRepo recommendRepo => RepositoryContainer.Resolve<RecommendRepo>();
        private static Mc.Mall.SharedRepository.ShopRepo shopRepo => RepositoryContainer.Resolve<Mc.Mall.SharedRepository.ShopRepo>();

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendList)]
        public ActionResult List(Enum.RecommendType type = Enum.RecommendType.Alone)
        {
            ViewBag.RecommendType = (int)type;
            return View();
        }
        /// <summary>
        /// 列表视图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        /// <param name="moduleID"></param>
        /// <param name="subModuleID"></param>
        /// <param name="keyword"></param>
        /// <param name="status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortDirection"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendList)]
        [HttpPost]
        public async Task<ActionResult> ListView(long mallID, Enum.RecommendType type, ModuleType? moduleID, ModuleType? subModuleID, string keyword, Status? status, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            if (type == Enum.RecommendType.Common)
                return await CommonListView(mallID, type, moduleID, subModuleID, keyword, status, jsFunc, sortBy, sortDirection, pageIndex, pageSize);
            var tuple = await recommendRepo.GetListAsync(mallID, type, moduleID, subModuleID, keyword, status, sortBy, sortDirection, pageIndex, pageSize);
            ViewBag.List = tuple.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            //ViewBag.SortBy = string.IsNullOrWhiteSpace(sortBy) ? "Rank" : sortBy;
            //ViewBag.SortDirection = string.IsNullOrWhiteSpace(sortDirection) ? "desc" : sortDirection;
            return View();
        }

        //private static readonly List<string> Modules1 = new List<string>
        //{
        //    $"{ModuleType.Shop}^{ModuleType.ShopDetail}",
        //    $"{ModuleType.Park}^{ModuleType.ParkPayment}",
        //    $"{ModuleType.Park}^{ModuleType.ParkHome}",
        //    $"{ModuleType.Tuan}^{ModuleType.TuanCategory}",
        //    $"{ModuleType.MG}^{ModuleType.MGScanQRReceiveCoupons}",
        //};
        private static readonly List<Tuple<ModuleType, ModuleType>> Modules = new List<Tuple<ModuleType,ModuleType>>
        {
            { new Tuple<ModuleType, ModuleType>(ModuleType.Shop,ModuleType.ShopDetail) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Shop,ModuleType.ShopList) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Park,ModuleType.ParkPayment) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Park,ModuleType.ParkHome) },
           // { new Tuple<ModuleType, ModuleType>(ModuleType.Park,ModuleType.ParkPaymentV3) },
            //{ new Tuple<ModuleType, ModuleType>(ModuleType.Park,ModuleType.ParkHomeV3) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Tuan,ModuleType.TuanCategory) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.MG,ModuleType.MGScanQRReceiveCoupons) },
            //{ new Tuple<ModuleType, ModuleType>(ModuleType.Restaurant,ModuleType.RestaurantQueueResult) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Bonus,ModuleType.QrCodeBonusSucc) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Bonus,ModuleType.PCodeBonusSucc) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Tuan,ModuleType.TuanPayResult) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.Promotion,ModuleType.PromotionList) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.BonusExchangeGift,ModuleType.BonusExchangeGiftList) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.DirectSeedingRoom,ModuleType.DirectSeedingRoomList) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.RentalOfGoods,ModuleType.RentalPayResult) },
            { new Tuple<ModuleType, ModuleType>(ModuleType.SignIn,ModuleType.SignIndex) },
        };
        private async Task InitCommonRecommend(long mallID)
        {
            foreach (var mod in Modules)
            {
                var exists = await recommendRepo.ExistsAsync(mallID, Enum.RecommendType.Common, mod.Item2);
                if (!exists)
                {
                    Entity.Recommend entity = new Entity.Recommend()
                    {
                        MallID = mallID,
                        ModuleID = mod.Item1,
                        ModuleName = mod.Item1.GetDesc(),
                        SubModuleID = mod.Item2,
                        SubModuleName = mod.Item2.GetDesc(),
                        RecommendType = Enum.RecommendType.Common,
                        CreatorID = Identity.CMSUser.ID,
                        Creator = Identity.CMSUser.Name,
                        UpdateTime = DateTime.MinValue,
                        //UpdatorID = Identity.CMSUser.ID,
                        //Updator = Identity.CMSUser.Name,
                        Status = Status.Freezed,
                        DisablePublicForPrivate = true,
                        IsEnableWechatAd = false,
                        WechatAdID = "",
                        Version=1
                    };
                    await recommendRepo.InsertAsync(entity);
                }
            }
        }
        /// <summary>
        /// 公共推荐位数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="type"></param>
        private async Task<ActionResult> CommonListView(long mallID, Enum.RecommendType type, ModuleType? moduleID, ModuleType? subModuleID, string keyword, Status? status, string jsFunc, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            await InitCommonRecommend(mallID);
            var tuple = await recommendRepo.GetListAsync(mallID, type, moduleID, subModuleID, keyword, status, sortBy, sortDirection, pageIndex, pageSize);
            ViewBag.List = tuple.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return View("CommonListView");
        }

        ///// <summary>
        ///// 获取二级模块
        ///// </summary>
        ///// <param name="moduleID"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public JsonResult GetSubModule(int? moduleID)
        //{
        //    try
        //    {
        //        if (!moduleID.HasValue)
        //            return null;
        //        var subModuleDict = EnumDict.SubModuleDict[(ModuleType)moduleID.Value];
        //        var list = new List<SelectObject>();
        //        foreach (var item in subModuleDict)
        //        {
        //            list.Add(new SelectObject { ID = (int)item.Key, Name = item.Value });
        //        }
        //        return JsonResult(list);
        //    }
        //    catch { return null; }
        //}

        [Filters.CheckPermission(PermissionList.RecommendList)]
        [HttpPost]
        public async Task<ActionResult> GetModuleListView(long mallID, ModuleType moduleType, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var viewName = "ShopListView";
            long count = 0;
            try
            {
            switch (moduleType)
            {
                case ModuleType.ShopDetail:
                    var list = await Task.FromResult(shopRepo.GetSuggestList(mallID, keyword, pageIndex, pageSize, nameof(Mall.GeneralEntity.Shop.ID), SortType.Descending));
                    count = await Task.FromResult(shopRepo.GetCount(mallID, keyword));
                    ViewBag.ShopList = list;
                    break;
                case ModuleType.TuanCategory:
                    viewName = "TuanCategoryListView";
                    var tuanCategoryList = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Tuan.API.ContractModel.TuanList.GetCategoryList { MallID = mallID });
                    if(tuanCategoryList.Code == 1 && tuanCategoryList.Data != null)
                        ViewBag.TuanCategoryList = tuanCategoryList.Data;
                    break;
            }
            }
            catch (Exception ex)
            {
            }
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View(viewName);
        }

        /// <summary>
        /// 验证模块存在 则返回对象
        /// </summary>
        /// <param name="moduleID"></param>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendList)]
        [HttpPost]
        public async Task<ActionResult> ExistsModuleInfo(long mallID, ModuleType moduleType, string refID)
        {
            try
            {
                Entity.Recommend entity = await recommendRepo.GetAsync(mallID, moduleType, refID);
                //Entity.Recommend entity = null;
                //switch (moduleType)
                //{
                //    case ModuleType.ShopDetail:
                //        entity = await recommendRepo.GetAsync(mallID, moduleType, refID);
                //        break;
                //    default:
                //        break;
                //}
                return JsonResult(entity);
            }
            catch { return null; }
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendEdit)]
        public async Task<ActionResult> Edit(long? id, Enum.RecommendType type = Enum.RecommendType.Alone,long mallId = 0)
        {
            if (type == Enum.RecommendType.Common)
                return await CommonEdit(id, mallId);
            if (id.HasValue)
            {
                var entity = await recommendRepo.GetAsync(id.Value);
                ViewBag.Recommend = entity;
            }
            return View();
        }
        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendEdit)]
        private async Task<ActionResult> CommonEdit(long? id,long mallId)
        {
            if (id.HasValue)
            {
                var entity = await recommendRepo.GetAsync(id.Value);
                if(entity.Version != 1 && (entity.ScrollPictureList == null || entity.ScrollPictureList.Count < 1))
                {
                    entity.ScrollPictureList = new List<Entity.RecommendPic>();
                    if (!string.IsNullOrEmpty(entity.Photo))
                    {
                        entity.ScrollPictureList.Add(new Entity.RecommendPic()
                        {
                            ID = "1",
                            Title = entity.Title,
                            Photo = entity.Photo,
                            Desc1 = entity.Desc1,
                            Desc2 = entity.Desc2,
                            Desc3 = entity.Desc3,
                            SysfunctionResID = entity.SysfunctionResID,
                            ResDesc = entity.ResDesc,
                            Sort = 1
                        });
                    }
                }
                ViewBag.Recommend = entity;
            }
            // 查询商场是否可以配置插件渠道广告 0 不可以 1、可以；
            var checkPlugin = CheckProjectAdvertiseStatus(mid: mallId);
            ViewBag.IsCanSettingPlugin = checkPlugin ? "1" : "0";

            return View("CommonEdit");
        }

        /// <summary>
        /// 遮罩广告保存
        /// </summary>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendEdit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> DoEdit(string formData, string sysfunctionData)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.Recommend>(formData, settings);
                    long? sysfResID = null;
                    if (!string.IsNullOrEmpty(sysfunctionData)&&model.ShowType==0&& model.RecommendType != Enum.RecommendType.Common)
                    {
                        Mall.Service.ContractModel.UpdateSysfunctionResRequest sysRequest = new Mall.Service.ContractModel.UpdateSysfunctionResRequest();
                        List<Mall.Service.ContractModel.SysfunctionResModel> updateList = new List<Mall.Service.ContractModel.SysfunctionResModel>();
                        var sysfuncModel = JsonConvert.DeserializeObject<Mall.Service.ContractModel.SysfunctionResModel>(sysfunctionData, settings);
                        updateList.Add(sysfuncModel);
                        sysRequest.UpdateList = updateList;
                        var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                        if (sysRes.Code != 1)
                            return Json(new { success = !flag, err = "跳转链接获取失败" });
                        sysfResID = sysRes.Data[0];
                    }
                    if (model.ID > 0)//编辑
                    {
                        var entity = await recommendRepo.GetAsync(model.ID);
                        entity.Status = model.Status;
                        entity.DisablePublicForPrivate = model.DisablePublicForPrivate;
                        entity.UpdatorID = Identity.CMSUser.ID;
                        entity.Updator = Identity.CMSUser.Name;
                        entity.UpdateTime = DateTime.Now;
                        entity.StartTime = model.StartTime;
                        entity.EndTime = model.EndTime;
                        if (entity.RecommendType == Enum.RecommendType.Common)
                        {
                            entity.ScrollPictureList = model.ScrollPictureList;
                            entity.Version = 1;
                            entity.IsEnableWechatAd = model.IsEnableWechatAd;
                            entity.WechatAdID = model.WechatAdID;
                            entity.WechatAdType = model.WechatAdType;
                            entity.AdvertisingChannel = model.AdvertisingChannel;
                        }
                        else
                        {
                            entity.ShowType = model.ShowType;
                            entity.ScrollPictureList = model.ScrollPictureList;
                            entity.SysfunctionResID = sysfResID;
                            entity.Title = model.Title;
                            entity.Photo = model.Photo;
                            entity.Desc1 = model.Desc1;
                            entity.Desc2 = model.Desc2;
                            entity.Desc3 = model.Desc3;

                        }
                        flag = await recommendRepo.UpdateAsync(model.ID,entity);
                    }
                    else//新增
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.SysfunctionResID = sysfResID;
                        if (model.RecommendType == Enum.RecommendType.Common||model.ShowType==1)
                        {
                            model.ScrollPictureList = model.ScrollPictureList;
                            model.Version = 1;
                        }
                        flag = await recommendRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Filters.CheckPermission(PermissionList.RecommendEdit)]
        public async Task<ActionResult> ChangeStatus(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await recommendRepo.ChangeStatusAsync(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        public ActionResult Test()
        {

            return View();
        }

        public async Task<ActionResult> Recover()
        {
            var recommendList = await recommendRepo.GetListAsync(t => t.Flag == 1);
            if (recommendList != null && recommendList.Count > 0)
            {
                foreach (var recommend in recommendList)
                {
                    recommend.Status = Status.Freezed;
                    recommend.Photo = "";
                    recommend.StartTime = DateTime.MinValue;
                    recommend.EndTime = DateTime.MinValue;
                    recommend.SysfunctionResID = null;

                    await recommendRepo.FindOneAndUpdateAsync(x => x.ID == recommend.ID, recommend);
                }

            }

            return View();
        }

        /// <summary>
        /// 保存系统功能信息
        /// </summary>
        /// <param name="sysfunctionData"></param>
        /// <returns></returns>
        public JsonResult SaveSysfunction(string sysfunctionData)
        {
            var flag = true;
            long sysfResID = 0;
            try
            {

                if (!string.IsNullOrEmpty(sysfunctionData))
                {
                    UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                    List<SysfunctionResModel> updateList = new List<SysfunctionResModel>();
                    var sysfuncModel = JsonConvert.DeserializeObject<SysfunctionResModel>(sysfunctionData, settings);
                    updateList.Add(sysfuncModel);
                    sysRequest.UpdateList = updateList;
                    var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                    if (sysRes.Code != 1)
                        return Json(new { success = !flag, err = "跳转连接获取失败" });
                    sysfResID = sysRes.Data[0];
                }
            }
            catch (Exception ex)
            {

                return Json(new { success = !flag, err = ex.Message });
            }

            return Json(new { success = true, sysfResID = sysfResID });
        }

        /// <summary>
        /// 查下配置的遮罩广告ID集合
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetListByCode(int code)
        {
            var basicDataList = new List<Mc.Content.MP.WebSite.Models.BasicDataModel>();
            //var searchCode = 
            var result =await Mc.Mall.Client.APIClient.GetInstance.GetBasicDataListAsync(new GetBasicDataListRequest()
            {
                code = code
            });
            if(result.Code == 1)
            {
                if(result.Data != null && result.Data.Count > 0)
                {
                    foreach(var item in result.Data)
                    {
                        basicDataList.Add(new Models.BasicDataModel()
                        {
                            ID = item.ID,
                            Name = item.Name,
                            Code = item.Code
                        }) ;
                    }
                }
                return Json(new { success = true, data = basicDataList });
            }
            else
            {
                return Json(new { success = false, mess = "查询微信广告数据失败"});
            }
        }

        #region 查询customv3  判断项目是否开启广告投放
        private bool CheckProjectAdvertiseStatus(long mid)
        {
            string url = WebConfig.Customv3_Service + "advertise/checkProjectAdvertiseStatus";
            var request = new CheckProjectAdvertiseStatusRequest(mid);
            try
            {
                var res = HttpClientUtil.Post<Customv3Result<Customerv3Data>>(url, JsonConvert.SerializeObject(request));
                if (res.m == 1 && res.d != null && res.d.bizCode == 1)
                {
                    return res.d.data;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }
        #endregion


    }


    /// <summary>
    /// select对象
    /// </summary>
    public class SelectObject
    {
        public int ID;
        public string Name;
    }
}