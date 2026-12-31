
using Mc.Mall.Entity;
using Mc.Mall.MP.Business;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using MongoDB.Driver;

using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.Enum;
using System.Data;
using MongoDB.Bson;
using System.Text;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System.IO;
using Mc.Brand.Contract.response;
using Mc.Mall.Code;
using SkiaSharp;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace Mc.Mall.MP.WebSite.Controllers
{

    public class ShopController : BaseController
    {
        private readonly ILogger<ShopController> _logger;
        public ShopController(ILogger<ShopController> logger)
        {
            _logger = logger;
        }
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }
        private SharedRepository.MallFloorPlanRepo mallFloorPlanRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SharedRepository.MallFloorPlanRepo>();
            }
        }

        private ShopConfigRepo shopConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopConfigRepo>();
            }
        }
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        private MallConfigBusiness mallConfigBusiness = new MallConfigBusiness();

        /// <summary>
        /// 商家列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopList)]
        public async Task<ActionResult> List()
        {
            if (Identity.IsMallPlatform)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == Identity.MallID, includeFieldExp: t => new { t.FloorList, t.BlockList });
                List<MallCategory> list = await mallCategoryRepo.GetListAsync(t => t.MallID == Identity.MallID && t.ParentID == 0 && t.Status == Enum.Status.Normal);
                ViewBag.mallcategorylist = list;
                if (mall != null)
                {
                    ViewBag.floorList = mall.FloorList;
                    ViewBag.blockList = mall.BlockList;
                }
                long shopId = 0;
                var shopIdStr = Request.Query["sid"];
                if (!string.IsNullOrWhiteSpace(shopIdStr) && long.TryParse(shopIdStr, out shopId) && shopId > 0)
                {
                    ViewBag.shopId = shopId;
                }
                else
                {
                    ViewBag.shopId = null;
                }

            }
            return View();
        }
        /// <summary>
        /// 商家列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopType">商户类型</param>
        /// <param name="commercialTypeID">业态类型</param>
        /// <param name="status">商户状态</param>
        /// <param name="infoIntegrity"></param>
        /// <param name="floorID">楼层</param>
        /// <param name="doorNo">铺位号</param>
        /// <param name="keyword">关键字搜索</param>
        /// <param name="sf">排序字段信息</param>
        /// <param name="sd">排序方式：升序或是降序</param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="shelfOffStatus">展示状态</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopList)]
        public async Task<ActionResult> ListView(long? mallID, int? shopType, int? commercialTypeID, int? status, int? floorID, string doorNo, int? infoID, int? blockID, string shopCode, string keyword, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 20,int shelfOffStatus = 0,int opStatus = 0)
        {
            long count = 0;

            //如果排序字段和排序方式为空需要设置默认值
            sf = string.IsNullOrEmpty(sf) ? "Rank" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;

            count = await shopRepo.GetCount(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, sf, sd, shelfOffStatus: shelfOffStatus,opStatus:opStatus);
            ViewBag.list = await shopRepo.GetList(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, sf, sd, pageIndex, pageSize, shelfOffStatus: shelfOffStatus, opStatus: opStatus);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            //返回排序信息字段和排序方式
            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == Identity.MallID);
            if (mallConfig != null && mallConfig.ProductModuleList != null)
            {
                ViewBag.isBaseNavigate2 = mallConfig.ProductModuleList.FirstOrDefault(t => t.ModuleCode == "BaseNavigate2.0") != null ? true : false;
            }
            return View();
        }

        /// <summary>
        /// 修改Shop状态
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        [IgnoreCheckMall]
        public async Task<JsonResult> UpdateShopStatus(long mallid, long shopid, Mc.Mall.Enum.Status status)
        {
            var shop = await shopRepo.GetAsync(x => x.MallID == mallid && x.ID == shopid);
            if (shop == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商家" });
            }
            var oldomcc = shop.ToBsonDocument();
            shop.Status = status;
            shop.UpdateTime = DateTime.Now;
            shop.Updator = Identity.CMSUser.Name;
            shop.UpdatorID = Identity.CMSUser.ID;

            await shopRepo.UpdateAsync(x => x.ID == shopid, shop, oldomcc);

            var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == shop.ID);
            if (shopconfig != null)
            {
                var oldsc = shopconfig.ToBsonDocument();
                shopconfig.Status = status;
                shopconfig.UpdateTime = DateTime.Now;
                shopconfig.Updator = Identity.CMSUser.Name;
                shopconfig.UpdatorID = Identity.CMSUser.ID;
                await shopConfigRepo.UpdateAsync(x => x.ShopID == shop.ID, shopconfig, oldsc);
            }


            return JsonResult(new { success = true, err = "" });
        }

        /// <summary>
        /// 修改Shop展示状态
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="shelfOff"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        [IgnoreCheckMall]
        public async Task<JsonResult> UpdateShopShelfOff(long mallid, long shopid, bool shelfOff)
        {
            var shop = await shopRepo.GetAsync(x => x.MallID == mallid && x.ID == shopid);
            if (shop == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商家" });
            }
            var oldomcc = shop.ToBsonDocument();
            shop.ShelfOff = shelfOff;
            shop.UpdateTime = DateTime.Now;
            shop.Updator = Identity.CMSUser.Name;
            shop.UpdatorID = Identity.CMSUser.ID;

            await shopRepo.UpdateAsync(x => x.ID == shopid, shop, oldomcc);

            return JsonResult(new { success = true, err = "" });
        }

        /// <summary>
        /// 修改Shop状态
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        public async Task<JsonResult> FrozenShop(long mallid, List<long> sid, Mc.Mall.Enum.Status status = Status.Freezed)
        {
            if (mallid <= 0 || sid == null || sid.Count <= 0)
            {
                return JsonResult(new { success = false, err = "参数异常！" });
            }
            foreach (var shopid in sid)
            {
                var shop = await shopRepo.GetAsync(x => x.MallID == mallid && x.ID == shopid);
                if (shop == null)
                {
                    return JsonResult(new { success = false, err = "参数错误，不存在此商家" });
                }
                var oldomcc = shop.ToBsonDocument();
                shop.Status = status;
                shop.UpdateTime = DateTime.Now;
                shop.Updator = Identity.CMSUser.Name;
                shop.UpdatorID = Identity.CMSUser.ID;

                await shopRepo.UpdateAsync(x => x.ID == shopid, shop, oldomcc);

                var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == shop.ID && x.Status != Status.Freezed);
                if (shopconfig != null)
                {
                    var oldsc = shopconfig.ToBsonDocument();
                    shopconfig.Status = status;
                    shopconfig.UpdateTime = DateTime.Now;
                    shopconfig.Updator = Identity.CMSUser.Name;
                    shopconfig.UpdatorID = Identity.CMSUser.ID;
                    await shopConfigRepo.UpdateAsync(x => x.ShopID == shop.ID, shopconfig, oldsc);
                }
            }

            return JsonResult(new { success = true, err = "" });
        }



        ///// <summary>
        ///// -禁用
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.ShopBasicEdit)]
        //[HttpPost]
        //public async Task<ActionResult> ChangeDisabledStatus(long id)
        //{
        //    var flag = false;

        //    try
        //    {
        //        if (id > 0)
        //        {
        //            var model = await shopRepo.GetAsync(id);
        //            model.Status = Mc.Mall.Enum.Status.Freezed;
        //            model.UpdateTime = DateTime.Now;
        //            model.UpdatorID = Identity.CMSUser.ID;
        //            model.Updator = Identity.CMSUser.Name;

        //            await shopRepo.UpdateOneAsync(x => x.ID == model.ID, model);
        //            flag = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = flag, err = ex.Message });
        //    }

        //    return Json(new { success = flag });
        //}

        ///// <summary>
        ///// -启用
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.ShopBasicEdit)]
        //[HttpPost]
        //public async Task<ActionResult> ChangeEnabledStatus(long id)
        //{
        //    var flag = false;

        //    try
        //    {
        //        if (id > 0)
        //        {
        //            var model = await shopRepo.GetAsync(id);
        //            model.Status = Mc.Mall.Enum.Status.Normal;
        //            model.UpdateTime = DateTime.Now;
        //            model.UpdatorID = Identity.CMSUser.ID;
        //            model.Updator = Identity.CMSUser.Name;

        //            await shopRepo.UpdateOneAsync(x => x.ID == model.ID, model);
        //            flag = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = flag, err = ex.Message });
        //    }

        //    return Json(new { success = flag });
        //}

        /// <summary>
        /// -删除
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeStatus(long id)
        {
            var flag = false;
            var shop = await shopRepo.GetAsync(x => x.ID == id);
            if (shop == null)
            {
                return JsonResult(new { success = false, err = "参数错误，不存在此商家" });
            }
            try
            {
                if (id > 0)
                {
                    var oldomcc = shop.ToBsonDocument();
                    shop.Status = Status.Deleted;
                    shop.UpdateTime = DateTime.Now;
                    shop.Updator = Identity.CMSUser.Name;
                    shop.UpdatorID = Identity.CMSUser.ID;
                    await shopRepo.UpdateAsync(x => x.ID == id, shop, oldomcc);

                    var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == shop.ID && x.Status != Status.Freezed);
                    if (shopconfig != null)
                    {
                        var oldsc = shopconfig.ToBsonDocument();
                        shopconfig.Status = Status.Deleted;
                        shopconfig.UpdateTime = DateTime.Now;
                        shopconfig.Updator = Identity.CMSUser.Name;
                        shopconfig.UpdatorID = Identity.CMSUser.ID;
                        await shopConfigRepo.UpdateAsync(x => x.ShopID == shop.ID, shopconfig, oldsc);
                    }
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改权重
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        [HttpPost]
        public async Task<ActionResult> ChangeRank(long id, int rank)
        {
            var flag = false;

            try
            {
                var shop = await shopRepo.GetAsync(t => t.ID == id);

                if (shop != null)
                {
                    var oldomcc = shop.ToBsonDocument();
                    shop.Rank = rank;
                    shop.UpdateTime = DateTime.Now;
                    shop.Updator = Identity.CMSUser.Name;
                    shop.UpdatorID = Identity.CMSUser.ID;
                    await shopRepo.UpdateAsync(x => x.ID == id, shop, oldomcc);

                    flag = true;

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        #region 商户新增、编辑
        ///// <summary>
        ///// 商户新增、编辑
        ///// </summary>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.ShopEdit)]
        //public async Task<ActionResult> Edit()
        //{
        //    var mallID = Identity.MallID;
        //    var shopID = Identity.ShopID;

        //    var shop = new Shop();
        //    var mall = new Mc.Mall.Entity.Mall();
        //    var shopConfig = new ShopConfig();

        //    var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
        //    if (mallconfig != null)
        //    {
        //        ViewBag.IsHaveBlock = mallconfig.IsHaveBlock;
        //    }
        //    else
        //    {
        //        ViewBag.IsHaveBlock = false;
        //    }

        //    if (shopID == 0)//新增
        //    {
        //        mall = await mallRepo.GetAsync(t => t.ID == mallID);
        //        ViewBag.Mall = mall;

        //    }
        //    else//编辑
        //    {
        //        ////权限判断(当前用户是否有权操作该商家)
        //        //if (!await CheckShopPermission(shopID))
        //        //{
        //        //    Util.CommonBLL.GotoError(1);
        //        //}
        //        //else
        //        //{
        //        shop = await shopRepo.GetAsync(t => t.ID == shopID);
        //        mall = await mallRepo.GetAsync(t => t.ID == shop.MallID);
        //        shopConfig = await shopConfigRepo.GetAsync(t => t.ShopID == shop.ID);

        //        ViewBag.ShopConfig = shopConfig;
        //        ViewBag.Shop = shop;
        //        ViewBag.Mall = mall;
        //        //}
        //    }

        //    List<MallCategory> mallcategoryList = await mallCategoryRepo.GetListAsync(t => t.MallID == mallID && t.ParentID == 0 && t.Status == Mc.Mall.Enum.Status.Normal);
        //    ViewBag.MallcategoryList = mallcategoryList;

        //    return View("Edit");
        //}

        /// <summary>
        /// 商户新增、编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        public async Task<ActionResult> EditV2()
        {
            var mallID = Identity.MallID;
            var shopID = Identity.ShopID;

            var shop = new Shop();
            var mall = new Mc.Mall.Entity.Mall();
            var shopConfig = new ShopConfig();

            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == mallID);
            if (mallconfig != null)
            {
                ViewBag.IsHaveBlock = mallconfig.IsHaveBlock;
            }
            else
            {
                ViewBag.IsHaveBlock = false;
            }

            #region 不同CRM类型跳转不同的积分规则地址
            var bonusRuleUrl = string.Format("{0}Member/MBonusRuleList?mallID={1}&groupID=1", WebConfig.SiteDomain_ClientUserMP, mallID);
            //会员卡配置
            Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest request = new Mc.ClientUser.Service.ContractModel.MallCardSettingGetRequest()
            {
                MallID = mallID,
            };
            var response = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
            if (response.Code == 1)
            {
                var mallCardSetting = response.Data;
                var crmType = mallCardSetting.CRMType;
                if (crmType == 3)
                {
                    bonusRuleUrl = string.Format("{0}Member/MBonusRuleList?mallID={1}&groupID=5", WebConfig.SiteDomain_ClientUserMP.Replace("user", "crm"), mallID);
                }
                if (crmType == 6)
                {
                    bonusRuleUrl = string.Format("{0}a/crm3/pointrule/consumepointrules?projectId={1}&groupID=5", WebConfig.SiteDomain_ClientUserMP.Replace("user", "crm"), mallID);
                }
            }
            #endregion

            ViewBag.BonusRuleUrl = bonusRuleUrl;

            if (shopID == 0)
            {
                mall = await mallRepo.GetAsync(t => t.ID == mallID);
                ViewBag.Mall = mall;

            }
            else
            {

                shop = await shopRepo.GetAsync(t => t.ID == shopID);
                mall = await mallRepo.GetAsync(t => t.ID == mallID);
                shopConfig = await shopConfigRepo.GetAsync(t => t.ShopID == shopID);

                ViewBag.ShopConfig = shopConfig;
                ViewBag.Shop = shop;
                ViewBag.Mall = mall;
            }
            #region 校验 是否使用猫酷地图
            var isMallMap = false;
            var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest() { MallID = shop.MallID });
            if (mallInfo != null && mallInfo.Data != null && mallInfo.Data.MapVersion == "BaseMap")
            {
                isMallMap = true;
            }
            #endregion

            List<MallCategory> mallcategoryList = await mallCategoryRepo.GetListAsync(t => t.MallID == mallID && t.Status == Mc.Mall.Enum.Status.Normal);
            ViewBag.MallcategoryList = mallcategoryList;
            ViewBag.IsMallMap = isMallMap;

            return View("EditV2");
        }

        //检查是否电话号码：支持固定电话（区号-主叫-分机）、手机号码、400
        private bool IsPhoneEx(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return false;
            }

            //var regFormat = @"^(0\d{2,3}-)?\d{7,8}(#\d{1,6})?$|^(((13[0-9]{1})|(15[0-9]{1})|(18[0-9]{1}))+\d{8})$|^400\d{7}(#\d{1,6})?$";
            var regFormat = @"^(\d{3,4}-)?\d{7,8}(#\d{1,6})?$|^1[0-9]\d{9}$";
            var reg = new System.Text.RegularExpressions.Regex(regFormat);
            return reg.IsMatch(phone);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ShopEdit)]
        
        public async Task<JsonResult> DoEdit(string formInfo, string ShopFloorString, bool isMallMap, string Desc)
        {
            var flag = false;
            try
            {
                var shop = Newtonsoft.Json.JsonConvert.DeserializeObject<Shop>(formInfo, settings);
                var shopConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<ShopConfig>(formInfo, settings);

                //不使用猫酷地图时 支持更新楼层铺位号
                if (!isMallMap)
                {
                    var mall = await mallRepo.GetAsync(shop.MallID);
                    var shopFloorList = ShopBusiness.GetShopFloorList(ShopFloorString, mall, shop.BlockID);
                    if (!string.IsNullOrEmpty(shopFloorList.Item2))
                    {
                        return Json(new { success = flag, err = shopFloorList.Item2 });
                    }
                    shop.ShopFloorList = shopFloorList.Item1;
                }

                //JS已校验
                //if(shop.TelphoneList!=null && shop.TelphoneList.Count > 0)
                //{
                //    if( shop.TelphoneList.Exists(t => IsPhoneEx(t.Phone) == false) )
                //    {
                //        return Json(new { success = flag, err = "无效的联系电话！<br>号码格式必须为“区号-主号码#分机号”，区号、分机号可不填。主号码可以是手机号。" });
                //    }
                //}

                //新增
                if (shop.ID == 0)
                {
                    if (!string.IsNullOrEmpty(shop.SearchNum))
                    {
                        var sp = await shopRepo.GetAsync(x => x.MallID == shop.MallID && x.Status != Enum.Status.Deleted && x.SearchNum == shop.SearchNum);
                        if (sp != null)
                        {
                            return Json(new { success = flag, err = "快速查询号已存在！" });
                        }
                    }
                    //if (!string.IsNullOrEmpty(shop.ShopCode))
                    //{
                    //    var sp = await shopRepo.GetAsync(x => x.MallID == shop.MallID && x.Status != Enum.Status.Deleted && x.ShopCode == shop.ShopCode);
                    //    if (sp != null)
                    //    {
                    //        return Json(new { success = flag, err = "商家编号已存在！" });
                    //    }
                    //}
                    shop.Status = Mc.Mall.Enum.Status.Normal;
                    shop.Desc = Desc;
                    shop.UpdatorID = Identity.CMSUser.ID;
                    shop.Updator = Identity.CMSUser.Name;
                    shop.UpdateTime = DateTime.Now;
                    await shopRepo.InsertAsync(shop);
                    var spconfig = await shopConfigRepo.GetAsync(t => t.MallID == shop.MallID && t.ShopID == shop.ID);
                    if (spconfig == null)
                    {
                        shopConfig.ShopID = shop.ID;
                        shopConfig.MallID = shop.MallID;
                        shopConfig.Status = Mc.Mall.Enum.Status.Normal;
                        shopConfig.UpdatorID = Identity.CMSUser.ID;
                        shopConfig.Updator = Identity.CMSUser.Name;
                        shopConfig.UpdateTime = DateTime.Now;
                        await shopConfigRepo.InsertAsync(shopConfig);
                    }
                    flag = true;
                }
                //编辑
                else
                {
                    var sp = await shopRepo.GetAsync(x => x.ID == shop.ID);
                    if (sp != null)
                    {
                        if (!string.IsNullOrEmpty(shop.SearchNum) && sp.SearchNum != shop.SearchNum)
                        {
                            var temp = await shopRepo.GetAsync(x => x.MallID == shop.MallID && x.Status != Enum.Status.Deleted && x.SearchNum == shop.SearchNum);
                            if (temp != null)
                            {
                                return Json(new { success = flag, err = "快速查询号已存在！" });
                            }
                        }

                    }
                    else
                    {
                        return Json(new { success = flag, err = "未找到相关数据！" });
                    }


                    await shopRepo.UpdateShop(shop.ID, shop, Identity.CMSUser.ID, Identity.CMSUser.Name, Desc, isMallMap);


                    //更新shopconfig字段

                    var shopconfig = await shopConfigRepo.GetAsync(t => t.ShopID == shop.ID);
                    if (shopconfig != null)
                    {
                        shopconfig.PasswordForVerify = shopConfig.PasswordForVerify;
                        shopconfig.IsComment = shopConfig.IsComment;
                        shopconfig.MallID = shop.MallID;
                        shopconfig.UpdatorID = Identity.CMSUser.ID;
                        shopconfig.Updator = Identity.CMSUser.Name;
                        shopconfig.UpdateTime = DateTime.Now;
                        //await shopConfigRepo.UpdateOneAsync(t => t.ShopID == shop.ID, shopconfig);
                        await shopConfigRepo.UpdateShopConfig(shopconfig.ID, shop.ID, shopconfig);
                    }
                    else
                    {
                        shopconfig = new ShopConfig();
                        shopconfig.PasswordForVerify = shopConfig.PasswordForVerify;
                        shopconfig.IsComment = shopConfig.IsComment;
                        shopconfig.MallID = shop.MallID;
                        shopconfig.UpdatorID = Identity.CMSUser.ID;
                        shopconfig.Updator = Identity.CMSUser.Name;
                        shopconfig.UpdateTime = DateTime.Now;
                        shopconfig.ShopID = shop.ID;
                        await shopConfigRepo.InsertAsync(shopconfig);
                    }

                    flag = true;
                }

                return Json(new { success = flag, err = "" });
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
        }

        /// <summary>
        /// 商户楼层信息编辑
        /// </summary>
        /// <param name="formInfo"></param>
        /// <param name="haveEditBrandInfo"></param>
        /// <param name="brandInfo"></param>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="doorLoc"></param>
        /// <param name="mapAreaID"></param>
        /// <param name="delLoc"></param>
        /// <param name="ShopFloorInfo">商铺和楼层对应关系集合</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        public async Task<ActionResult> DoEditShopFloor(string formInfo, string shopFloorInfo, string deleteLocInfo)
        {
            var flag = false;
            try
            {
                if (!string.IsNullOrEmpty(formInfo))
                {
                    var basicInfo = JsonConvert.DeserializeObject<Shop>(formInfo, settings);

                    var mall = await mallRepo.GetAsync(t => t.ID == basicInfo.MallID);

                    //设置商铺楼层对应关系列表
                    var shopFloorList = new List<ShopFloor>();
                    if (!string.IsNullOrEmpty(shopFloorInfo))
                    {
                        shopFloorList = JsonConvert.DeserializeObject<List<ShopFloor>>(shopFloorInfo, settings);
                    }
                    //已经删除的对应关系
                    var deleteLocList = new List<ShopFloor>();
                    if (!string.IsNullOrEmpty(deleteLocInfo))
                    {
                        deleteLocList = JsonConvert.DeserializeObject<List<ShopFloor>>(deleteLocInfo, settings);
                    }
                    //编辑
                    if (basicInfo.ID > 0)
                    {
                        //获取制定商铺对应信息
                        var shop = await shopRepo.GetAsync(t => t.ID == basicInfo.ID);
                        var oldshop = shop.ToBsonDocument();

                        #region 采用最新商铺信息更新数据库中的商铺信息-原有数据
                        //加入shop商场原本楼层和铺号对应关系信息
                        deleteLocList.AddRange(shop.ShopFloorList);

                        #endregion

                        #region 更新商铺楼层对应关系列表

                        if (shopFloorList.Count > 0)
                        {
                            //为原始楼层和铺号添加信息采用列表的第一行信息进行填充
                            shop.DoorNo = shopFloorList[0].DoorNo;
                            shop.InnerLocation = new InnerLoc(shopFloorList[0].InnerLocationX, shopFloorList[0].InnerLocationY);
                            //商铺楼层对应关系列表
                            shop.ShopFloorList = shopFloorList;
                        }
                        #endregion

                        //更新记录

                        await shopRepo.UpdateAsync(t => t.ID == shop.ID, shop, oldshop);

                        flag = true;

                        //定义新的重复楼层编号相同的商铺信息列表
                        var SameShopFloorLists = new List<ShopFloor>();
                        //定义新的不重复楼层编号相同的商铺信息列表
                        var SingleShopFloorLists = new List<ShopFloor>();
                        //获取当前shop的商铺编号和楼层的对应关系
                        var ShopFloorLists = shop.ShopFloorList;

                        if (ShopFloorLists != null && ShopFloorLists.Count > 0)
                        {
                            foreach (ShopFloor sf in ShopFloorLists)
                            {
                                //提取FloorID相同的数据信息进行特殊处理
                                if (SameShopFloorLists.Where(a => a.FloorID == sf.FloorID) != null && SameShopFloorLists.Where(a => a.FloorID == sf.FloorID).Count() < 1 && ShopFloorLists.Where(a => a.FloorID == sf.FloorID).Count() > 1)
                                {
                                    SameShopFloorLists.AddRange(ShopFloorLists.Where(a => a.FloorID == sf.FloorID));
                                }
                                //提取FloorID没有重复的数据进行正常处理
                                if (SingleShopFloorLists.Where(a => a.FloorID == sf.FloorID) != null && SingleShopFloorLists.Where(a => a.FloorID == sf.FloorID).Count() < 1 && ShopFloorLists.Where(a => a.FloorID == sf.FloorID).Count() == 1)
                                {
                                    SingleShopFloorLists.AddRange(ShopFloorLists.Where(a => a.FloorID == sf.FloorID));
                                }
                            }
                        }

                        //先删除已经在界面中删除过的对应关系的定位信息
                        if (deleteLocList.Count > 0)
                        {
                            foreach (ShopFloor shopFloor in deleteLocList)
                            {
                                //删除定位信息
                                if (shopFloor.DelLoc && !string.IsNullOrWhiteSpace(shopFloor.MapAreaID))
                                {
                                    var color = "#FFFFFF";


                                    var floorPlan = mallFloorPlanRepo.Get(t => t.MallID == shop.MallID && t.FloorID == shopFloor.FloorID);
                                    var content = floorPlan.SVG;

                                    XNamespace xmlns = "http://www.w3.org/2000/svg";
                                    XElement svg = XElement.Parse(content, LoadOptions.PreserveWhitespace);

                                    var g = svg.Elements().Where(x => (x.Attribute("id") != null && x.Attribute("id").Value == shopFloor.MapAreaID)).First();
                                    g.Elements().First().SetAttributeValue("fill", color);

                                    var svgContent = "<!--?xml version=\"1.0\" encoding=\"utf-8\"?-->\n\n" + svg.ToString();

                                    await ShopBusiness.UpdateMallFloorPlan(shop.MallID, shopFloor.FloorID, shopFloor.MapAreaID, svgContent, Identity.CMSUser.ID, Identity.CMSUser.Name);
                                }
                            }
                        }

                        //针对重复的floorid信息进行定位更新处理
                        if (SameShopFloorLists.Count > 0)
                        {
                            //TODO 将字符串统一采用枚举的方式展现
                            await ShopBusiness.SetLoctionInfo("Same", SameShopFloorLists, Identity.CMSUser.Name, Identity.CMSUser.ID, shop, basicInfo);
                            //SetLoctionInfo("Single", SameShopFloorLists, shop, basicInfo);
                        }

                        //针对不重复的floorid信息进行定位更新处理
                        if (SingleShopFloorLists.Count > 0)
                        {

                            //TODO 将字符串统一采用枚举的方式展现
                            await ShopBusiness.SetLoctionInfo("Single", SingleShopFloorLists, Identity.CMSUser.Name, Identity.CMSUser.ID, shop, basicInfo);
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 获取获取铺位/商家/车位位置数据/商户对应业态颜色
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floorID"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetFloorData(long mallID, int floorID, int? dychCommercialTypeID)
        {
            var success = false;
            var shopList = new List<GeneralEntity.FloorShop>();
            var mapAreaList = new List<GeneralEntity.FloorMapArea>();
            var parkingList = new List<GeneralEntity.FloorParking>();
            var mallFloorPlan = mallFloorPlanRepo.Get(t => t.MallID == mallID && t.FloorID == floorID);// MallFloorPlanBLL.Get(mallID, floorID);

            string color = "#FFFFFF";
            var mallcategory = await mallCategoryRepo.GetAsync(t => t.MallID == mallID && t.Code == (dychCommercialTypeID.HasValue ? dychCommercialTypeID.Value : 0));
            if (mallcategory != null)
            {
                color = mallcategory.Color;
            }
            if (mallFloorPlan != null)
            {
                success = true;
                shopList = mallFloorPlan.ShopList;
                mapAreaList = mallFloorPlan.MapAreaList;
                parkingList = mallFloorPlan.ParkingList;
            }
            return Json(new { success = success, shopList = shopList, mapAreaList = mapAreaList, parkingList = parkingList, color });
        }

        [HttpPost]
        [IgnoreCheckMall]
        public async Task<JsonResult> CheckVerifyRepeatIsExist(long shopid, long mallId, string passwordforverify)
        {
            try
            {
                if (!string.IsNullOrEmpty(passwordforverify))
                {
                    var model = await shopConfigRepo.GetAsync(t => t.MallID == mallId && t.PasswordForVerify == passwordforverify && t.ShopID != shopid && t.Status != Status.Deleted);
                    if (model != null)
                    {
                        return Json(new { success = false, err = "此口令已被使用" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }

            return Json(new { success = true });
        }
        #endregion

        #region 商家信息导入、导出

        /// <summary>
        /// 导入商家信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        public ActionResult Excel(long mallid)
        {
            var user = CheckLoginUtil.GetLoginUser();
            ViewBag.MallID = mallid;
            ViewBag.UserID = user.ID;
            ViewBag.SelMenu = "Shop";

            return View();
        }

        /// <summary>
        /// 批量修改商家信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        public ActionResult ExcelUpdate(long mallid)
        {
            var user = CheckLoginUtil.GetLoginUser();
            ViewBag.MallID = mallid;
            ViewBag.UserID = user.ID;
            ViewBag.SelMenu = "Shop";

            return View();
        }

        /// <summary>
        /// 批量导入Logo
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopEdit)]
        public ActionResult ImportLogo(long mallid)
        {
            var user = CheckLoginUtil.GetLoginUser();
            ViewBag.MallID = mallid;
            ViewBag.UserID = user.ID;
            //ViewBag.SelMenu = "Shop";

            return View();
        }

        /// <summary>
        /// 批量导入Photo
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public ActionResult ImportPhoto(long mallid)
        {
            ViewBag.MallID = mallid;
            ViewBag.UserID = Identity.CMSUser.ID; ;

            return View();
        }

        /// <summary>
        /// 导出商户logo
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopType"></param>
        /// <param name="commercialTypeID"></param>
        /// <param name="status"></param>
        /// <param name="floorID"></param>
        /// <param name="doorNo"></param>
        /// <param name="infoID"></param>
        /// <param name="blockID"></param>
        /// <param name="shopCode"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<ActionResult> DownShopLogo(long mallID, int? shopType, int? commercialTypeID, int? status, int? floorID, string doorNo, int? infoID, int? blockID, string shopCode, string keyword)
        {
            var sf = "Rank";
            var sd = "desc";
            var list = await shopRepo.GetList(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, sf, sd, 1, 999999);

            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallID;
            exportexcel.ExportExcelType = ExportExcelType.ShopLogo;

            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            try
            {
                if (list != null && list.Any())
                {
                    var directory = Server.MapPath(string.Format("/shopLogo/{0}_{1}", Identity.CMSUser.ID, mallID));
                    CreateDirectory(directory);
                    foreach (var item in list)
                    {
                        if (!string.IsNullOrEmpty(item.Logo))
                        {
                            var path = string.Format("{0}/{1}_{2}.png", directory, item.ID, "Logo");
                            try
                            {
                                SKBitmap image = await ImageHelper.GetImageFromUrlAsync(Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Logo));
                                using (var image1 = SKImage.FromBitmap(image))
                                using (var data = image1.Encode(SKEncodedImageFormat.Png, 100))
                                using (var stream = System.IO.File.OpenWrite(path))
                                {
                                    data.SaveTo(stream);
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "商户Logo导出失败ShopID:"+item.ID);
                            }

                        }
                        if (!string.IsNullOrEmpty(item.Photo))
                        {
                            var path = string.Format("{0}/{1}_{2}.png", directory, item.ID, "Head");
                            try
                            {
                                var image =await ImageHelper.GetImageFromUrlAsync(Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Photo));
                                using (var image1 = SKImage.FromBitmap(image))
                                using (var data = image1.Encode(SKEncodedImageFormat.Png, 100))
                                using (var stream = System.IO.File.OpenWrite(path))
                                {
                                    data.SaveTo(stream);
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "商户头图导出失败ShopID:" + item.ID);
                            }

                        }
                    }
                    var zipFilePath = Path.Combine(directory, mallID + "ShopImg.zip");
                    string err = "";
                    Web.Util.Zip.ZipFile(directory, zipFilePath, out err);
                    if (!string.IsNullOrWhiteSpace(err))
                    {
                        var itemDesc = "图片压缩失败";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }

                    var zipFileName = string.Format("{0}{1}.zip", mallID, "ShopImg");
                    //上传Oss
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(CommonBLL.UploadBasePath, "public", zipFilePath);
                    var url = uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(zipFileName);
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, url));

                    //删除生成的图片
                    if (System.IO.Directory.Exists(directory)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(directory, true); //删除已空文件夹                 
                    }

                    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });

                }
                else
                {
                    return JsonResult(new { success = false, mess = "没有可导出的数据" });
                }
            }
            catch (Exception e)
            {
                var itemDesc = "商场图片下载失败";
                _logger.LogError(e, "DownShopLogo error");
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc + e.Message + e.StackTrace));
                return JsonResult(new { success = false, mess = "商场图片下载失败，" + e.Message + e.StackTrace });
            }
        }

        /// 下载excel(筛选条件)
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="shopType"></param>
        /// <param name="keyword"></param>
        /// <param name="floorID"></param>
        /// <param name="doorNo"></param>
        /// <param name="cmtID"></param>
        /// <param name="subcmtID"></param>
        /// <param name="tel"></param>
        /// <param name="status"></param>
        /// <param name="beginOpenTime"></param>
        /// <param name="endOpenTime"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionList.ShopList)]
        public async Task DownSearchExcel(long? mallID, int? shopType, int? commercialTypeID, int? status, int? floorID, string doorNo, int? infoID, int? blockID, string shopCode, string keyword,int shelfOffStatus = 0,int opStatus = 0)
        {
            #region 直接下载

            try
            {
                var mall = await mallRepo.GetAsync(x => x.ID == mallID.Value);
                if (mall == null && mall.Status != Mc.Mall.Enum.Status.Normal)
                {
                   await Response.WriteAsync("<script>alert('商场已被冻结无法进行此操作')</script>");
                }
                var list = await shopRepo.GetList(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, shelfOffStatus: shelfOffStatus,opStatus:opStatus);

                string strName = string.Format("商户信息_搜索{0}_{1}.xls", new Random().Next(99), DateTime.Now.ToString("MM-dd"));

                if (list == null || list.Count == 0)
                {
                    await Response.WriteAsync("<script>alert(没有任何数据)</script>");
                }
                foreach (var item in list)
                {
                    var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == item.ID);
                    if (shopconfig != null)//用Updator暂存一下
                    {
                        item.Updator = shopconfig.PasswordForVerify;
                    }
                    else
                    {
                        item.Updator = "";
                    }
                }

                Mc.Web.Util.ExcelHelper.ExportExcel(GetShopExcelDataTable(list), Server.MapPath("/Temp/"), strName);

                //var fleInfo = new System.IO.FileInfo(WebConfig.SiteDomain_Current + "Temp/" + strName);
                var fleInfo = new System.IO.FileInfo(Server.MapPath("/Temp/" + strName));
                Response.Clear();
                //System.Web.HttpContext.Current.Response.Charset = "gb2312";
                //System.Web.HttpContext.Current.Response.ContentType = "application/vnd.ms-excel;charset=gb2312";
                Response.ContentType = "application/octet-stream";
                //处理firefox文件名乱码问题
                var userAgent = Request.Headers["User-Agent"].ToString().ToLower();
                if (userAgent.Contains("firefox"))
                {
                    Response.Headers.Add("Content-Disposition", $"attachment;filename=\"{strName}\"");
                }
                else
                {
                    Response.Headers.Add("Content-Disposition", $"attachment;filename={HttpUtility.UrlEncode(strName)}");
                }
                Response.Headers.Add("Content-Encoding", "GB2312");

                Response.Headers.Add("Content-Length", fleInfo.Length.ToString());
                // 读取文件并写入响应
                using (var stream = new FileStream(fleInfo.FullName, FileMode.Open, FileAccess.Read))
                {
                    await stream.CopyToAsync(Response.Body);
                }

                // 确保响应已完成
                await Response.Body.FlushAsync();

            }
            catch (Exception ex)
            {
                await Response.WriteAsync("<script>alert(" + ex.ToString() + ")</script>");
            }

            #endregion
        }

        private static DataTable GetShopExcelDataTable(IEnumerable<Shop> shopList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("ShopType", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("SecondaryName", typeof(string));
            // 导出表格暂不生成所在街区列
            // dt.Columns.Add("BlockName", typeof(string));
            dt.Columns.Add("FloorDoorNo", typeof(string));
            dt.Columns.Add("CommercialTypeName", typeof(string));
            dt.Columns.Add("SubCommercialTypeName", typeof(string));
            dt.Columns.Add("PerCost", typeof(string));
            dt.Columns.Add("TelphoneList", typeof(string));
            dt.Columns.Add("PromotionInfo", typeof(string));
            dt.Columns.Add("PromotionEndTime", typeof(string));
            dt.Columns.Add("OpStatus", typeof(string));
            dt.Columns.Add("BusinessHours", typeof(string));
            dt.Columns.Add("Desc", typeof(string));
            dt.Columns.Add("ShopCode", typeof(string));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("SearchNum", typeof(string));
            dt.Columns.Add("PasswordForVerify", typeof(string));
            dt.Columns.Add("Area", typeof(string));
            dt.Columns.Add("TagList", typeof(string));
            dt.Columns.Add("Corner", typeof(string));
            dt.Columns.Add("ConerColor", typeof(string));
            dt.Columns.Add("PraiseSum", typeof(string));
            dt.Columns.Add("Rank", typeof(string));
            dt.Columns.Add("PinYin", typeof(string));
            dt.Columns.Add("CommentCount", typeof(string));
            dt.Columns.Add("Tip", typeof(string));
            dt.Columns.Add("MainID", typeof(string));
            dt.Columns.Add("ShelfOff", typeof(string));

            DataRow row = dt.NewRow();
            row["ID"] = "ID";
            row["ShopType"] = "商户类型";
            row["Name"] = "商户名称";
            row["SecondaryName"] = "商户别名";
            // row["BlockName"] = "所在街区";
            row["FloorDoorNo"] = "楼层铺位号";
            row["CommercialTypeName"] = "商户一级业态";
            row["SubCommercialTypeName"] = "商户二级业态";
            row["PerCost"] = "人均消费";
            row["TelphoneList"] = "联系电话";
            row["PromotionInfo"] = "卡优惠";
            row["PromotionEndTime"] = "卡优惠结束时间";
            row["OpStatus"] = "营业状态";
            row["BusinessHours"] = "营业时间";
            row["Desc"] = "简介";
            row["ShopCode"] = "自定义编号";
            row["Address"] = "地址";
            row["SearchNum"] = "快速查询号";
            row["PasswordForVerify"] = "核销口令";
            row["Area"] = "营业面积";
            row["TagList"] = "标签";
            row["Corner"] = "角标";
            row["ConerColor"] = "角标颜色";
            row["PraiseSum"] = "点赞数";
            row["Rank"] = "排序权重";
            row["PinYin"] = "名称拼音";
            row["CommentCount"] = "评论数";
            row["Tip"] = "关键信息状况";
            row["MainID"] = "主数据系统ID";
            row["ShelfOff"] = "展示状态";
            dt.Rows.Add(row);

            //dt.Columns.Add("ID", typeof(string));
            //dt.Columns.Add("商户类型", typeof(string));
            //dt.Columns.Add("商户名称", typeof(string));
            //dt.Columns.Add("快速查询号", typeof(string));
            //dt.Columns.Add("名称拼音", typeof(string));
            //dt.Columns.Add("商户别名", typeof(string));
            //dt.Columns.Add("所在街区", typeof(string));
            //dt.Columns.Add("所在楼层", typeof(string));
            //dt.Columns.Add("商铺编号", typeof(string));
            //dt.Columns.Add("商家一级业态", typeof(string));
            //dt.Columns.Add("商家二级业态", typeof(string));
            //dt.Columns.Add("卡优惠", typeof(string));
            //dt.Columns.Add("人均消费", typeof(string));
            //dt.Columns.Add("营业状态", typeof(string));
            //dt.Columns.Add("联系电话", typeof(string));
            //dt.Columns.Add("关键信息状况", typeof(string));
            //dt.Columns.Add("排序权重", typeof(string));
            //dt.Columns.Add("点赞数", typeof(string));
            //dt.Columns.Add("评论数", typeof(string));
            //dt.Columns.Add("简介", typeof(string));

            if (shopList != null)
            {
                foreach (var shop in shopList)
                {
                    DataRow dr = dt.NewRow();

                    if (!string.IsNullOrEmpty(shop.Desc) && shop.Desc.Length > 30000)
                    {
                        shop.Desc = "简介长度过长,未能成功导出";
                    }
                    dr["ID"] = shop.ID.ToString();
                    dr["ShopType"] = shop.ShopType.Description();
                    dr["Name"] = shop.Name;
                    dr["SecondaryName"] = shop.SecondaryName;
                    // dr["BlockName"] = shop.BlockName;
                    //dr["FloorName"] = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? String.Join(",", shop.ShopFloorList.Select(x => x.FloorName).ToArray()) : "";
                    //dr["DoorNo"] = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList.Select(x => x.DoorNo).FirstOrDefault() : "";


                    dr["FloorDoorNo"] = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? String.Join(";", shop.ShopFloorList.Select(x => (x.FloorName + (string.IsNullOrEmpty(x.DoorNo) ? "" : ",") + x.DoorNo)).ToArray()) : "";

                    dr["CommercialTypeName"] = shop.CommercialTypeName;
                    dr["SubCommercialTypeName"] = shop.SubCommercialTypeName;
                    dr["PerCost"] = shop.PerCost;
                    dr["TelphoneList"] = shop.TelphoneList != null && shop.TelphoneList.Count > 0 ? String.Join("/", shop.TelphoneList.Select(x => ((string.IsNullOrEmpty(x.PhoneRemark) ? "" : x.PhoneRemark + "：") + x.Phone)).ToArray()) : "";
                    dr["PromotionInfo"] = shop.PromotionInfo;
                    dr["PromotionEndTime"] = shop.PromotionEndTime.HasValue ? shop.PromotionEndTime.Value.ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss") : "";
                    dr["OpStatus"] = shop.OpStatus.Description();
                    dr["BusinessHours"] = shop.BusinessHours;
                    string desc = null;
                    if (!string.IsNullOrEmpty(shop.Desc))
                    {
                        desc = System.Text.RegularExpressions.Regex.Replace(shop.Desc, "<[^>]+>", "");
                    }
                    if (!string.IsNullOrEmpty(desc))
                    {
                        desc = System.Text.RegularExpressions.Regex.Replace(desc, "&[^;]+;", "");
                    }
                    dr["Desc"] = desc;
                    dr["ShopCode"] = shop.ShopCode;
                    dr["Address"] = shop.Address;
                    dr["SearchNum"] = shop.SearchNum;
                    dr["PasswordForVerify"] = shop.Updator;
                    dr["Area"] = shop.Area;
                    dr["TagList"] = shop.TagList != null && shop.TagList.Count > 0 ? String.Join("/", shop.TagList.ToArray()) : "";
                    dr["Corner"] = shop.Corner;
                    dr["ConerColor"] = shop.ConerColor;
                    dr["PraiseSum"] = shop.PraiseSum;
                    dr["Rank"] = shop.Rank;
                    dr["PinYin"] = shop.PinYin;
                    dr["CommentCount"] = shop.CommentCount;
                    var tip = "";
                    List<string> tips = new List<string>();
                    if (string.IsNullOrEmpty(shop.Logo))
                    {
                        tips.Add("缺logo");
                    }
                    if (string.IsNullOrEmpty(shop.Photo))
                    {
                        tips.Add("缺头图");
                    }
                    if (shop.TelphoneList == null || shop.TelphoneList.Count == 0)
                    {
                        tips.Add("缺电话");
                    }
                    if (string.IsNullOrEmpty(shop.Desc))
                    {
                        tips.Add("缺简介");
                    }
                    if (shop.ShopFloorList == null || shop.ShopFloorList.Count == 0)
                    {
                        tips.Add("缺落位");
                    }
                    if (string.IsNullOrEmpty(shop.Name) || string.IsNullOrEmpty(shop.PinYin) || shop.CommercialTypeID == 0 || shop.SubCommercialTypeID == 0)
                    {
                        tips.Add("缺必填项");
                    }
                    if (tips.Count > 0)
                    {
                        tip = string.Join("、", tips);
                    }
                    else
                    {
                        tip = "完整";
                    }
                    dr["Tip"] = tip;
                    dr["MainID"] = shop.MainID;
                    dr["ShelfOff"] = shop.ShelfOff ? "下架" : "上架";


                    //dr["ID"] = shop.ID.ToString();
                    //dr["商户类型"] = shop.ShopType.Description();
                    //dr["商户名称"] = shop.Name;
                    //dr["快速查询号"] = shop.SearchNum;
                    //dr["名称拼音"] = shop.PinYin;
                    //dr["商家别名"] = shop.SecondaryName;
                    //dr["所在街区"] = shop.BlockName;
                    //dr["所在楼层"] = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? String.Join(",", shop.ShopFloorList.Select(x => x.FloorName).ToArray()) : "";
                    //dr["商铺编号"] = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList.Select(x => x.DoorNo).FirstOrDefault() : "";
                    //dr["商家一级业态"] = shop.CommercialTypeName;
                    //dr["商家二级业态"] = shop.SubCommercialTypeName;
                    //dr["卡优惠"] = (shop.PromotionEndTime.HasValue && shop.PromotionEndTime.Value > DateTime.Now) ? shop.PromotionInfo : "";
                    //dr["人均消费"] = shop.PerCost;
                    //dr["营业状态"] = shop.OpStatus.Description();
                    //dr["联系电话"] = shop.TelphoneList != null && shop.TelphoneList.Count > 0 ? String.Join("/", shop.TelphoneList.Select(x => x.Phone).ToArray()) : "";
                    //var tip = "";
                    //List<string> tips = new List<string>();
                    //if (string.IsNullOrEmpty(shop.Logo))
                    //{
                    //    tips.Add("缺logo");
                    //}
                    //if (string.IsNullOrEmpty(shop.Photo))
                    //{
                    //    tips.Add("缺头图");
                    //}
                    //if (shop.TelphoneList == null || shop.TelphoneList.Count == 0)
                    //{
                    //    tips.Add("缺电话");
                    //}
                    //if (string.IsNullOrEmpty(shop.Desc))
                    //{
                    //    tips.Add("缺简介");
                    //}
                    //if (shop.ShopFloorList == null || shop.ShopFloorList.Count == 0)
                    //{
                    //    tips.Add("缺落位");
                    //}
                    //if (tips.Count > 0)
                    //{
                    //    tip = string.Join("、", tips);
                    //}
                    //else
                    //{
                    //    tip = "完整";
                    //}
                    //dr["关键信息状况"] = tip;
                    //dr["排序权重"] = shop.Rank;
                    //dr["点赞数"] = shop.PraiseSum;
                    //dr["评论数"] = shop.CommentCount;
                    //dr["简介"] = shop.Desc;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion


        #region 商户配置
        [CheckPermission(PermissionList.ShopConfig)]
        public async Task<ActionResult> ShopConfig()
        {
            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            var shopList = await shopRepo.GetShopListAsync(Identity.MallID);
            ViewBag.mallconfig = mallconfig;
            ViewBag.shopList = shopList;
            return View();
        }

        [CheckPermission(PermissionList.ShopConfigEdit)]
        [HttpPost]
        public async Task<JsonResult> SaveShopConfig(long mallID, string data, bool IsBranWallEnable, string RecommendShopList, string BranWallPhoto, ShopListDisplayType ShopListDisplayType)
        {
            List<long> shopList = new List<long>();
            if (!string.IsNullOrEmpty(RecommendShopList))
            {
                shopList = new List<long>(RecommendShopList.Split(',').Select(x => long.Parse(x))).ToList();
            }
            var flag = false;
            var err = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(data))
                {
                    var datalist = JsonConvert.DeserializeObject<List<ShopCollate>>(data, settings);
                    var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == mallID);
                    if (mallconfig != null)
                    {
                        if (datalist != null && datalist.Count > 0)
                        {
                            foreach (var item in datalist)
                            {
                                if (string.IsNullOrEmpty(item.Name))
                                {
                                    item.Name = item.ShopSort.Description();
                                }
                            }
                            //await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == mallconfig.ID, u => u.Set(x => x.ShopCollateList, datalist), mallconfig.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                            await mallConfigBusiness.ModifyMallConfig(mallconfig.ID, datalist, IsBranWallEnable, shopList, BranWallPhoto, ShopListDisplayType, Identity.CMSUser.ID, Identity.CMSUser.Name);
                            flag = true;
                        }
                    }
                }
            }
            catch
            {
                return Json(new { success = flag, err = "数据错误，请重试！" });
            }
            return Json(new { success = flag });
        }
        #endregion

        #region 分享
        [CheckPermission(PermissionList.ShopEdit)]
        [IgnoreCheckMall]
        public async Task<ActionResult> ShopShareConfig()
        {
            if (Identity.MallID > 0 && Identity.ShopID > 0)
            {
                var shopconfig = await shopConfigRepo.GetAsync(x => x.MallID == Identity.MallID && x.ShopID == Identity.ShopID && x.Status != Status.Deleted);
                ViewBag.shopconfig = shopconfig;
            }
            return View();
        }
        [HttpPost]
        [CheckPermission(PermissionList.ShopEdit)]
        [IgnoreCheckMall]
        public async Task<JsonResult> SaveShopShareConfig(long mallID, long shopID, string data)
        {
            var flag = false;
            var err = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(data) && shopID > 0 && mallID > 0)
                {
                    var weixinrelay = JsonConvert.DeserializeObject<Entity.Common.WeixinRelay>(data, settings);
                    var shopconfig = await shopConfigRepo.GetAsync(x => x.MallID == mallID && x.ShopID == shopID && x.Status != Status.Deleted);
                    if (shopconfig != null)
                    {
                        if (weixinrelay != null)
                        {
                            //await shopConfigRepo.FindOneAndUpdateAsync(x => x.ID == shopconfig.ID, u => u.Set(x => x.WeixinRelay, weixinrelay), shopconfig.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
                            await shopConfigRepo.UpdateShopShareConfig(shopconfig.ID, weixinrelay, Identity.CMSUser.ID, Identity.CMSUser.Name);
                            flag = true;
                        }
                    }
                }
                else
                {
                    return Json(new { success = flag, err = "数据错误，请重试！" });
                }
            }
            catch
            {
                return Json(new { success = flag, err = "数据错误，请重试！" });
            }
            return Json(new { success = flag });
        }

        #endregion
        //商户电话导到新字段
        public async Task<JsonResult> InitShopTelphoneList()
        {
            int count1 = 0;
            int count2 = 0;
            int count3 = 0;
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser && Identity.MallID == 0)
            {
                var list = await shopRepo.GetListAsync(t => (t.TelphoneList == null || t.TelphoneList.Count == 0) && !String.IsNullOrEmpty(t.Telphone));
                count1 = list.Count;

                //完全匹配的电话
                var list1 = list.Where(t => IsPhoneEx(t.Telphone)).ToList();
                foreach (var t in list1)
                {
                    t.TelphoneList = new List<TelPhone>();
                    t.TelphoneList.Add(new TelPhone() { Phone = t.Telphone });

                    await shopRepo.FindOneAndUpdateAsync(x => x.ID == t.ID,
                        ShopRepo.Update.Set("TelphoneList", t.TelphoneList).
                        Set("UpdatorID", Identity.CMSUser.ID).
                        Set("UpdateTime", DateTime.Now), t.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);

                    count2++;
                }

                //带/分隔符的电话
                var list2 = list.Where(t => t.Telphone.IndexOf("/") >= 0).ToList();
                foreach (var t in list2)
                {
                    t.TelphoneList = new List<TelPhone>();

                    var tels = t.Telphone.Split('/');
                    foreach (var phone in tels)
                    {
                        if (IsPhoneEx(phone))
                        {
                            t.TelphoneList.Add(new TelPhone() { Phone = phone });
                        }
                    }

                    if (t.TelphoneList.Count > 0)
                    {
                        await shopRepo.FindOneAndUpdateAsync(x => x.ID == t.ID,
                            ShopRepo.Update.Set("TelphoneList", t.TelphoneList).
                            Set("UpdatorID", Identity.CMSUser.ID).
                            Set("UpdateTime", DateTime.Now), t.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);

                        count3++;
                    }
                }

            }
            return JsonResult(new { success = true, err = string.Format("在新电话字段没有值的商户中，有旧电话商户数{0}，其中有效电话商户数{1}、带分隔电话商户数{2}", count1, count2, count3) });
        }


        #region 刷数据
        /// <summary>
        /// 调整商户楼层铺位号结构
        /// </summary>
        /// <returns></returns>
        //public async Task<JsonResult> RepairShopFloorDoorNo(long mallid)
        //{
        //    List<Shop> shoplist = new List<Shop>();
        //    if (mallid>0)
        //    {
        //        shoplist = await shopRepo.GetListAsync(x =>x.MallID==mallid && x.Status != Status.Deleted);
        //    }
        //    else
        //    {
        //        shoplist = await shopRepo.GetListAsync(x => x.Status != Status.Deleted);
        //    }
        //    foreach (var shop in shoplist)
        //    {
        //        if (shop.ShopFloorList != null && shop.ShopFloorList.Count>0)
        //        {
        //            List<ShopFloor> shopfloorlist = new List<ShopFloor>();
        //            foreach (var item in shop.ShopFloorList)
        //            {
        //                if(!string.IsNullOrEmpty(item.DoorNo))
        //                {
        //                    var doorlist=item.DoorNo.Split(',');
        //                    ShopFloor sf = new ShopFloor();
        //                    foreach (var doorno in doorlist)
        //                    {
        //                        sf.DoorNo = doorno;

        //                        sf.FloorID = item.FloorID;
        //                        sf.FloorName = item.FloorName;
        //                        sf.InnerLocationX = item.InnerLocationX;
        //                        sf.InnerLocationY = item.InnerLocationY;
        //                        sf.MapAreaID = item.MapAreaID;
        //                        sf.DelLoc = item.DelLoc;
        //                        shopfloorlist.Add(sf);
        //                    }
        //                }
        //            }
        //            if (shopfloorlist.Count>0)
        //            {
        //                shop.DoorNo = shopfloorlist[0].DoorNo;
        //            }

        //            await shopRepo.FindOneAndUpdateAsync(x => x.ID == shop.ID, ShopRepo.Update.Set(x => x.ShopFloorList, shopfloorlist));
        //        }
        //    }
        //    return JsonResult(new {success=true });
        //}
        #endregion

        #region 导入数据

        /// <summary>
        /// Excel导入更新
        /// </summary>
        [CheckPermission(PermissionList.ShopBatchUpdate)]
        public async Task<ActionResult> UploadExcelUpdateShop(long mallID, long userID)
        {
            var user = CheckLoginUtil.GetUserByID(userId: userID);
            var mall = await mallRepo.GetAsync(mallID);
            if (mall == null || mall.Status != Mc.Mall.Enum.Status.Normal)
            {
                return Json(new { IsSuccess = false, err = "商场已被冻结无法进行此操作" });
            }
            #region 保存临时文件
            var upLoadFile = Request.Form.Files["Filedata"];
            string strFileName = upLoadFile.FileName;
            string file = Server.MapPath(string.Format("/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
            using (var stream = new FileStream(file, FileMode.Create))
            {
                await upLoadFile.CopyToAsync(stream);
            }
            #endregion

            var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "商户", true);
            List<Shop> shopList = new List<Shop>();
            StringBuilder sb = null;
            StringBuilder sbError = new StringBuilder();
            Shop shop = null;
            Block block = null;
            List<ShopFloor> shopfloorList;
            var mallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == mallID && x.ParentID == 0 && x.Status == Status.Normal);
            var submallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == mallID && x.ParentID != 0 && x.Status == Status.Normal);
            //快速查询号临时存储
            var dicSearchNum = new Dictionary<long, string>();
            //核销口令临时存储
            var dicPasswordForVerify = new Dictionary<long, string>();
            List<long> IdIndex = new List<long>();
            if (dt != null)
            {
                var coloumns = dt.Columns;
                if (!coloumns.Contains("ID"))
                {
                    return Json(new { IsSuccess = false, err = "请保留ID列在模板上" });
                }
                int nI = 2;
                foreach (DataRow row in dt.Rows)
                {
                    if (nI == 2)
                    {
                        nI++;
                        continue;
                    }

                    IdIndex.Add(0);
                    sb = new StringBuilder();

                    #region 检查商户ID
                    if (row["ID"] == null || string.IsNullOrWhiteSpace(row["ID"].ToString().Trim()))
                    {
                        nI++;
                        continue;
                    }
                    long shopID = 0;
                    if (!long.TryParse(row["ID"].ToString().Trim(), out shopID))
                    {
                        sb.AppendFormat("第{0}行的商户编号请填入正确的格式</br>", nI);
                        sbError.Append(sb);
                        nI++;
                        continue;
                    }
                    shop = await shopRepo.GetAsync(x => x.MallID == mallID && x.ID == shopID);
                    if (shop == null)
                    {
                        sb.AppendFormat("第{0}行的商户编号或商户名查询不到对应商户</br>", nI);
                        sbError.Append(sb);
                        nI++;
                        continue;
                    }
                    if (shop.Status == Status.Deleted)
                    {
                        sb.AppendFormat("第{0}行的商户编号是删除状态，无法更新</br>", nI);
                        sbError.Append(sb);
                        nI++;
                        continue;
                    }
                    if (dicSearchNum.ContainsKey(shop.ID))
                    {
                        var index = IdIndex.IndexOf(shop.ID);
                        sb.AppendFormat("第{0}行的商户编号与第{1}行重复，请检查</br>", nI, index + 3);
                        sbError.Append(sb);
                        nI++;
                        continue;
                    }
                    else
                    {
                        dicSearchNum.Add(shop.ID, string.Empty);
                        dicPasswordForVerify.Add(shop.ID, string.Empty);
                    }
                    IdIndex[IdIndex.Count - 1] = shop.ID;
                    #endregion

                    if (CheckNotNull(coloumns, row, "Name"))
                    {
                        var shopname = row["Name"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(shopname))
                        {
                            if (shopname.Length > 50)
                            {
                                sb.AppendFormat("第{0}行的商户名称长度不能超过50个字符</br>", nI);
                            }
                            else
                            {
                                shop.Name = shopname;
                                try
                                {
                                    if (Mc.Web.Util.Common.IsContainsChineseLetter(shop.Name))
                                    {
                                        shop.PinYin = Mc.Web.Util.Common.ConvertChineseToPinyin(shop.Name, false, true).ToLower().Trim();
                                    }
                                    else
                                    {
                                        shop.PinYin = Mc.Web.Util.Common.ConvertChineseToPinyin(shop.Name, false, false).ToLower().Trim();
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的商户名称不允许为空</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "ShopType"))
                    {
                        var strShopType = row["ShopType"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strShopType))
                        {
                            if (!DataDict.ShopTypeDict.ContainsValue(strShopType))
                            {
                                sb.AppendFormat("第{0}行的商户类型填的内容不能识别，请按下拉框的内容填写或者直接选择下拉框的内容</br>", nI);
                            }
                            else
                            {
                                shop.ShopType = DataDict.ShopTypeDict.First(p => p.Value == strShopType).Key;
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的商户类型不允许为空</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "SecondaryName"))
                    {
                        var secondaryname = row["SecondaryName"].ToString().Trim();
                        if (secondaryname.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的商户别名长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.SecondaryName = secondaryname;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "BlockName"))
                    {
                        string blockName = row["BlockName"].ToString().Trim();
                        if (!string.IsNullOrEmpty(blockName))
                        {

                            if (mall.BlockList != null && mall.BlockList.Exists(c => c.Name == blockName))
                            {
                                block = mall.BlockList.Find(c => c.Name == blockName);
                                shop.BlockID = block.ID;
                                shop.BlockName = block.Name;
                            }
                            else
                            {
                                sb.AppendFormat("第{0}行的所在街区不存在</br>", nI);
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的所在街区不允许为空</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "FloorDoorNo"))
                    {
                        shopfloorList = new List<ShopFloor>();
                        string floordoorno = row["FloorDoorNo"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(floordoorno))
                        {
                            List<string> aList = floordoorno.Split(';', '；').Distinct().ToList();
                            if (aList != null)
                            {
                                //定义一个shopfloor对象
                                ShopFloor shopFloor = null;
                                foreach (string strFloorDoorNo in aList)
                                {
                                    string[] itemfloordoorno = strFloorDoorNo.Split(',', '，');
                                    string strFloorName = itemfloordoorno != null && itemfloordoorno.Count() > 0 ? itemfloordoorno[0] : "";
                                    string strDoorNo = itemfloordoorno != null && itemfloordoorno.Count() > 1 ? itemfloordoorno[1] : "";
                                    if (string.IsNullOrEmpty(strFloorName))
                                    {
                                        sb.AppendFormat("第{0}行的所在楼层没填</br>", nI);
                                        continue;
                                    }

                                    shopFloor = new ShopFloor();
                                    if (block != null)
                                    {
                                        // 如果存在街区信息时需要进行特殊处理，因为需要把floor信息放到shopfloorlist对象中
                                        if (block.FloorList != null && block.FloorList.Exists(c => c.Name == strFloorName))
                                        {
                                            shopFloor.FloorID = block.FloorList.Find(c => c.Name == strFloorName).ID;
                                            shopFloor.FloorName = block.FloorList.Find(c => c.Name == strFloorName).Name;
                                            shopFloor.DoorNo = strDoorNo;
                                        }
                                        else
                                        {
                                            sb.AppendFormat("第{0}行的填的楼层无法与街区关联,请先去商场页面<a href='" + Url.Action("BlockFloorConfig", "Mall", new { mallid = mall.ID, groupID = 8 }) + "' target='blank'>关联楼层</a></br>", nI);
                                        }
                                    }
                                    else
                                    {
                                        if (mall.FloorList != null && mall.FloorList.Exists(c => c.Name == strFloorName))
                                        {
                                            shopFloor.FloorID = mall.FloorList.Find(c => c.Name == strFloorName).ID;
                                            shopFloor.FloorName = mall.FloorList.Find(c => c.Name == strFloorName).Name;
                                            shopFloor.DoorNo = strDoorNo;
                                        }
                                        else
                                        {
                                            sb.AppendFormat("第{0}行的填的所在楼层无法在数据库中找到对应的楼层,请先去商场页面<a href='" + Url.Action("BlockFloorConfig", "Mall", new { mallid = mall.ID, groupID = 8 }) + "' target='blank'>添加楼层</a></br>", nI);
                                        }
                                    }
                                    shopfloorList.Add(shopFloor);
                                }
                                //TODO 关于商铺号信息的保存以后进行优化时操作，目前不做任何变更，还是保存在之前的shop.DoorNo字段中，具体的维护到新的楼层对应商铺信息中维护到shopfloorlist
                                //维护好对应的楼层和商铺多对多的对应关系后讲shopfloorlist集合付给shop对象集合
                                shop.ShopFloorList = shopfloorList;
                                shop.DoorNo = shopfloorList != null && shopfloorList.Count > 0 ? shopfloorList[0].DoorNo : "";
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的所在楼层不允许为空</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "CommercialTypeName"))
                    {
                        string commercialTypeName = row["CommercialTypeName"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(commercialTypeName))
                        {
                            CommercialTypeFormat(ref commercialTypeName);
                            var commercialType = mallcategorylist.FirstOrDefault(p => p.Name == commercialTypeName);
                            if (commercialType == null)
                            {
                                sb.AppendFormat("第{0}行的填的商家一级业态无法在数据库中找到对应的业态</br>", nI);
                            }
                            else
                            {
                                shop.CommercialTypeID = commercialType.Code;
                                shop.CommercialTypeName = commercialTypeName;
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的填的商家一级业态不允许为空</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "SubCommercialTypeName"))
                    {
                        string subCommercialTypeName = row["SubCommercialTypeName"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(subCommercialTypeName))
                        {
                            CommercialTypeFormat(ref subCommercialTypeName);
                            var subCommercialType = submallcategorylist.FirstOrDefault(p => p.Name == subCommercialTypeName && p.ParentID == shop.CommercialTypeID);
                            if (subCommercialType == null)
                            {
                                sb.AppendFormat("第{0}行的填的商家二级业态无法在数据库中找到对应的业态</br>", nI);
                            }
                            else
                            {
                                shop.SubCommercialTypeName = subCommercialTypeName;
                                shop.SubCommercialTypeID = subCommercialType.Code;
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的填的商家二级业态不允许为空</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "PerCost"))
                    {
                        var strPerCost = row["PerCost"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strPerCost))
                        {
                            int perCost = 0;
                            if (!int.TryParse(row["PerCost"].ToString(), out perCost))
                            {
                                sb.AppendFormat("第{0}行的填的人均消费不是数字格式,请修改后重试</br>", nI);
                            }
                            else
                            {
                                shop.PerCost = perCost;
                            }
                        }
                        else
                        {
                            shop.PerCost = 0;
                        }

                    }

                    if (CheckNotNull(coloumns, row, "OpStatus"))
                    {
                        var strOpStatus = row["OpStatus"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strOpStatus))
                        {
                            if (!DataDict.OperatingStatusDict.ContainsValue(strOpStatus))
                            {
                                sb.AppendFormat("第{0}行的营业状态填的内容不能识别，请按下拉框的内容填写或者直接选择下拉框的内容</br>", nI);
                            }
                            else
                            {
                                shop.OpStatus = DataDict.OperatingStatusDict.First(p => p.Value == strOpStatus).Key;
                            }
                        }
                        else
                        {
                            sb.AppendFormat("第{0}行的营业状态填的内容不能识别，请按下拉框的内容填写或者直接选择下拉框的内容</br>", nI);
                        }
                    }

                    if (CheckNotNull(coloumns, row, "BusinessHours"))
                    {
                        var businessHours = row["BusinessHours"].ToString().Trim();
                        if (businessHours.Length > 100)
                        {
                            sb.AppendFormat("第{0}行的营业时间字符串不能超过100</br>", nI);
                        }
                        else
                        {
                            shop.BusinessHours = businessHours;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "Desc"))
                    {
                        shop.Desc = row["Desc"].ToString().Trim();
                    }

                    if (CheckNotNull(coloumns, row, "TelphoneList"))
                    {
                        List<TelPhone> TelphoneList = new List<TelPhone>();
                        var telphonelist = row["TelphoneList"].ToString();
                        if (!string.IsNullOrWhiteSpace(telphonelist))
                        {

                            string[] telarr = telphonelist.Split('/');
                            for (int m = 0; m < telarr.Length; m++)
                            {
                                TelPhone telmodel = new TelPhone();
                                var temp = telarr[m];
                                if (!temp.Contains("：") && !temp.Contains(":"))
                                {
                                    telmodel.Phone = temp;
                                }
                                else
                                {
                                    if (temp.Contains("："))
                                    {
                                        string[] temparr = temp.Split('：');
                                        telmodel.PhoneRemark = temparr[0];
                                        telmodel.Phone = temparr[1];
                                    }
                                    else if (temp.Contains(":"))
                                    {
                                        string[] temparr = temp.Split(':');
                                        telmodel.PhoneRemark = temparr[0];
                                        telmodel.Phone = temparr[1];
                                    }
                                }
                                TelphoneList.Add(telmodel);
                            }
                            shop.TelphoneList = TelphoneList;
                        }
                        else
                        {
                            shop.TelphoneList = null;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "PromotionInfo"))
                    {
                        var promotioninfo = row["PromotionInfo"].ToString();
                        if (promotioninfo.Length > 200)
                        {
                            sb.AppendFormat("第{0}行的商户卡优惠长度不能超过200个字符</br>", nI);
                        }
                        else
                        {
                            shop.PromotionInfo = promotioninfo;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "ShopCode"))
                    {
                        var shopcode = row["ShopCode"].ToString();
                        if (shopcode.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的自定义编号长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.ShopCode = shopcode;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "Address"))
                    {
                        var address = row["Address"].ToString();
                        if (address.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的地址长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            shop.Address = address;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "SearchNum"))
                    {
                        var searchnum = row["SearchNum"].ToString();
                        if (searchnum.Length > 50)
                        {
                            sb.AppendFormat("第{0}行的快速查询号长度不能超过50个字符</br>", nI);
                        }
                        else
                        {
                            dicSearchNum[shop.ID] = searchnum;
                            shop.SearchNum = searchnum;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "Area"))
                    {
                        var strArea = row["Area"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strArea))
                        {
                            double area;
                            if (!double.TryParse(row["Area"].ToString(), out area))
                            {
                                sb.AppendFormat("第{0}行的填的营业面积不是数字格式,请修改后重试</br>", nI);
                            }
                            else
                            {
                                shop.Area = area;
                            }
                        }
                        else
                        {
                            shop.Area = 0;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "TagList"))
                    {
                        var taglist = row["TagList"].ToString();
                        if (!string.IsNullOrWhiteSpace(taglist))
                        {
                            List<string> TagList = taglist.Split('/').ToList();
                            shop.TagList = TagList;
                        }
                        else
                        {
                            shop.TagList = null;
                        }

                    }

                    if (CheckNotNull(coloumns, row, "Corner"))
                    {
                        var corner = row["Corner"].ToString();
                        if (corner.Length > 3)
                        {
                            sb.AppendFormat("第{0}行的角标长度不能超过3个字符</br>", nI);
                        }
                        else
                        {
                            shop.Corner = corner;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "ConerColor"))
                    {
                        var conercolor = row["ConerColor"].ToString().Trim();
                        if (conercolor.Length > 0 && conercolor.Length != 7)
                        {
                            sb.AppendFormat("第{0}行的角标颜色格式不正确</br>", nI);
                        }
                        else
                        {
                            shop.ConerColor = conercolor;
                        }
                    }

                    if (CheckNotNull(coloumns, row, "PraiseSum"))
                    {
                        var strPraiseSum = row["PraiseSum"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strPraiseSum))
                        {
                            int praiseSum;
                            if (!int.TryParse(strPraiseSum, out praiseSum))
                            {
                                sb.AppendFormat("第{0}行的填的点赞数不是数字格式,请修改后重试</br>", nI);
                            }
                            else
                            {
                                shop.PraiseSum = praiseSum;
                            }
                        }
                        else
                        {
                            shop.PraiseSum = 0;
                        }

                    }

                    if (CheckNotNull(coloumns, row, "Rank"))
                    {
                        var strRank = row["Rank"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strRank))
                        {
                            int rank;
                            if (!int.TryParse(row["Rank"].ToString(), out rank))
                            {
                                sb.AppendFormat("第{0}行的填的排序权重不是数字格式,请修改后重试</br>", nI);
                            }
                            else
                            {
                                shop.Rank = rank;
                            }
                        }
                        else
                        {
                            shop.Rank = 0;
                        }

                    }

                    if (CheckNotNull(coloumns, row, "MainID"))
                    {
                        var strMainID = row["MainID"].ToString().Trim();
                        shop.MainID = strMainID;
                    }

                    if (CheckNotNull(coloumns, row, "PasswordForVerify"))
                    {
                        var passwordforverify = row["PasswordForVerify"].ToString();
                        if (passwordforverify.Length > 12)
                        {
                            sb.AppendFormat("第{0}行的核销口令长度不能超过12个字符</br>", nI);
                        }
                        else
                        {
                            dicPasswordForVerify[shop.ID] = passwordforverify;
                        }

                    }

                    if (CheckNotNull(coloumns, row, "PromotionEndTime"))
                    {
                        var strPromotionEndTime = row["PromotionEndTime"].ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(strPromotionEndTime))
                        {
                            double promotiontime;
                            if (double.TryParse(row["PromotionEndTime"].ToString(), out promotiontime))
                            {
                                var birthdayDate = DateTime.FromOADate(Convert.ToDouble(promotiontime));
                                shop.PromotionEndTime = birthdayDate;
                            }
                            else
                            {
                                DateTime promotionendtime;
                                if (DateTime.TryParse(row["PromotionEndTime"].ToString(), out promotionendtime))
                                {
                                    shop.PromotionEndTime = promotionendtime;
                                }
                                else
                                {
                                    sb.AppendFormat("第{0}行的填的卡优惠结束时间格式不正确,请修改后重试</br>", nI);
                                }
                            }
                        }
                        else
                        {
                            shop.PromotionEndTime = null;
                        }

                    }


                    if (sb.Length == 0)
                    {
                        shopList.Add(shop);
                    }
                    sbError.Append(sb);

                    nI++;
                }
            }
            else
            {
                //清除临时文件
                if (System.IO.File.Exists(file))
                {
                    System.IO.File.Delete(file);
                }
                return Json(new { IsSuccess = false, err = "表格数据格式有误，无法读取到相关的数据,请查看表的格式或者修改下面的表名再上传" });
            }

            //清除临时文件
            if (System.IO.File.Exists(file))
            {
                System.IO.File.Delete(file);
            }

            foreach (var item in shopList)
            {
                sb = new StringBuilder();
                if (!string.IsNullOrEmpty(dicSearchNum[item.ID]))
                {
                    var sp = await shopRepo.GetAsync(x => x.ID != item.ID && x.Status != Enum.Status.Deleted && x.SearchNum == dicSearchNum[item.ID]);
                    if (sp != null)
                    {
                        sb.AppendFormat("商户编号\"" + item.ID + "\"的快速查询号已被其他商户占用,请修改后重试</br>");
                        sbError.Append(sb);
                        break;
                    }
                }
                if (!string.IsNullOrEmpty(dicPasswordForVerify[item.ID]))//口令
                {
                    var sp = await shopConfigRepo.GetAsync(x => x.ShopID != item.ID && x.Status != Enum.Status.Deleted && x.PasswordForVerify == dicPasswordForVerify[item.ID]);
                    if (sp != null)
                    {
                        sb.AppendFormat("商户编号\"" + item.ID + "\"的核销口令已被其他商户占用,请修改后重试</br>");
                        sbError.Append(sb);
                        break;
                    }
                }

                Shop nShop = await shopRepo.GetAsync(x => x.ID == item.ID && x.Status != Status.Deleted);
                var oldomcc = nShop.ToBsonDocument();
                item.UpdateTime = DateTime.Now;
                item.Updator = user.Name;
                item.UpdatorID = user.ID;
                if (!string.IsNullOrEmpty(dicPasswordForVerify[item.ID]))
                {
                    var spconfig = await shopConfigRepo.GetAsync(t => t.MallID == item.MallID && t.ShopID == item.ID);
                    if (spconfig == null)
                    {
                        ShopConfig shopConfig = new ShopConfig();
                        shopConfig.PasswordForVerify = dicPasswordForVerify[item.ID];
                        shopConfig.ShopID = nShop.ID;
                        shopConfig.MallID = nShop.MallID;
                        shopConfig.CreateTime = DateTime.Now;
                        shopConfig.Creator = user.Name;
                        shopConfig.CreatorID = user.ID;
                        shopConfig.UpdateTime = DateTime.Now;
                        shopConfig.Updator = user.Name;
                        shopConfig.UpdatorID = user.ID;
                        await shopConfigRepo.InsertAsync(shopConfig);
                    }
                    else
                    {
                        spconfig.PasswordForVerify = dicPasswordForVerify[item.ID];
                        spconfig.UpdateTime = DateTime.Now;
                        spconfig.Updator = user.Name;
                        spconfig.UpdatorID = user.ID;
                        await shopConfigRepo.UpdateOneAsync(t => t.ID == spconfig.ID, spconfig);
                    }
                }
                await shopRepo.UpdateAsync(x => x.ID == item.ID, item, oldomcc);
            }

            return Json(new { IsSuccess = shopList.Count > 0, err = sbError.ToString() });
        }
        /// <summary>
        /// 检测空列
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool CheckNotNull(DataColumnCollection columns, DataRow row, string filed)
        {
            return columns.Contains(filed) && row[filed] != null;
        }
        /// <summary>
        /// 检测空行
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        public bool CheckRow(DataRow row)
        {
            foreach (var coloum in row.ItemArray)
            {
                if (coloum != null && !string.IsNullOrWhiteSpace(coloum.ToString()))
                {
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 导入商户excel特殊处理
        /// </summary>
        /// <param name="commercialType">因为excel 公式-名称管理器的名称不能有'/'所以换成'_'，这里替换回'_'</param>
        private void CommercialTypeFormat(ref string commercialType)
        {
            if (!string.IsNullOrEmpty(commercialType))
            {
                commercialType = commercialType.Replace("_", "/");
                if (commercialType.EndsWith("/"))
                {
                    commercialType = commercialType.Remove(commercialType.Length - 1);
                }
            }
        }
        #endregion

        /// <summary>
        /// 同步商户配置状态
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> UpdateShopConfigStatus()
        {
            var flag = true;
            int pageSize = 1000;
            for (int i = 1; i <= 9999999; i++)
            {
                var shopConfigList = await shopConfigRepo.GetListAsync(limit: pageSize, skip: (i - 1) * pageSize);
                if (shopConfigList.Count > 0)
                {
                    foreach (var shopconfig in shopConfigList)
                    {
                        //更新shopConfig
                        var shop = await shopRepo.GetAsync(x => x.ID == shopconfig.ShopID);
                        if ((shop != null && shopconfig.Status != shop.Status))
                        {
                            shopconfig.Status = shop.Status;
                            shopconfig.UpdateTime = DateTime.Now;
                            await shopConfigRepo.UpdateOneAsync(x => x.ShopID == shop.ID, shopconfig);
                        }
                    }
                }
                else
                {
                    break;
                }
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 获取品牌管理列表数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetBrandList(string keyword = "", int pageIndex = 1, int pageSize = 10)
        {
            var brandList = new List<GetBrandListDTO>();

            var res = await Mc.Brand.Client.APIClient.GetInstance.GetBrandListAsync(new Brand.Contract.request.GetBrandPageListRequest()
            {
                Keyword = keyword,
                PageIndex = pageIndex,
                PageSize = pageSize
            });
            if (res.m == 1 && res.d != null && res.d.BizCode == 1 && res.d.Data != null)
            {
                brandList = res.d.Data;

            }
            brandList.Insert(0, new GetBrandListDTO() { Id = -1, CName = keyword });

            return Json(new { total = brandList.Count, brandList = brandList });
        }


        private static void CreateDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                foreach (var item in Directory.GetFileSystemEntries(directory))
                {
                    System.IO.File.Delete(item);
                }
            }
            else
            {
                Directory.CreateDirectory(directory);
            }
        }

        #region 业态数据
        /// <summary>
        /// 业态数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ShopCategoryPerEdit)]
        public async Task<JsonResult> SyncShopCategory(long? categoryMall)
        {
            if(categoryMall.HasValue && categoryMall.Value > 0)
            {
                var startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var categoryList = await mallCategoryRepo.GetNormalList(mallID: categoryMall.Value);
                if(categoryList == null || categoryList.Count == 0)
                {
                    return Json(new { success = false, mess = "该商场下没有业态数据" });
                }
                var shopList = await shopRepo.GetNotDelShopList(mallID: categoryMall.Value);
                if(shopList == null || shopList.Count == 0)
                {
                    return Json(new { success = false, mess = "该商场下没有商户数据" });
                }
                foreach(var item in shopList)
                {
                    await ModifyShopCommercialTypeName(categoryList:categoryList,shop:item);
                }
                var endTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                return Json(new { success = true, mess = $"已完成{startTime}☞{endTime}" });
            }
            else
            {
                return Json(new { success = false, mess = "请传入商场ID" });
            }
        }

        private async Task ModifyShopCommercialTypeName(List<MallCategory> categoryList,Shop shop)
        {
            var findEn = categoryList.Find(x => x.Code == shop.CommercialTypeID);
            if(findEn != null && findEn.ID > 0)
            {
                await shopRepo.ModifyCommercialTypeName(shopID: shop.ID, commercialTypeName: findEn.Name);
            }
        }
        #endregion

    }
}