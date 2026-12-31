using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MongoDB.Driver;
using Mc.Mall.MP.Business;
using Mc.Mall.Enum.Restaurant;
using System.Data;
using Mc.Mall.Code;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class RestaurantController : BaseController
    {
        private MallQueueConfigRepo mallQueueConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallQueueConfigRepo>();
            }
        }

        private MallCateringConfigRepo mallCateringConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCateringConfigRepo>();
            }
        }
        private MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }

        private ShopQueueConfigRepo shopQueueConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopQueueConfigRepo>();
            }
        }


        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private ShopCateringConfigRepo shopCateringConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopCateringConfigRepo>();
            }
        }

        private ThirdPartyShopCodeRepositoryAsync thirdPartyShopCodeRepositoryAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>();
            }
        }

        private BookRepo bookRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BookRepo>();
            }
        }

        private TicketRepo ticketRepo
        {
            get
            {
                return RepositoryContainer.Resolve<TicketRepo>();
            }
        }

        private TicketLogRepo ticketLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<TicketLogRepo>();
            }
        }

        private ExportExcelRepo exportExcelRepo = MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>();

        private static List<OrderItem> defaultOrderRules = new List<OrderItem>() {
            new OrderItem {  Key=1, Name ="默认排序", IsDefault=true },
            new OrderItem {  Key=7, Name ="排号优先" },
            new OrderItem {  Key=8, Name ="订座优先" },
            new OrderItem {  Key=10, Name ="点菜优先" },
            new OrderItem {  Key=2, Name ="点赞最多"},
            new OrderItem {  Key=3, Name ="优惠优先" },
            new OrderItem {  Key=4, Name ="团购优先" },
            new OrderItem {  Key=9, Name ="活动优先" },
            new OrderItem {  Key=5, Name ="名称A~Z" },
            new OrderItem {  Key=6, Name ="名称Z~A" }
        };

        private static List<int> defaultPeopleCount = new List<int>() {
            1,2,3,4,5,6,7,8,9,10
        };

        [CheckPermission(PermissionList.CateringConfig)]
        public async Task<ActionResult> MallCateringConfig(long mallID)
        {
            List<MallCategory> list = await mallCategoryRepo.GetListAsync(t => t.MallID == mallID && t.ParentID == 0 && t.Status == Enum.Status.Normal);
            ViewBag.mallcategorylist = list;

            var entity = await mallQueueConfigRepo.GetAsync(x => x.MallID == mallID);
            ViewBag.MallQueueConfig = entity;
            ViewBag.Rules = defaultOrderRules;
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.CateringConfig)]
        public async Task<JsonResult> DoMallCateringConfigEdit(string postData)
        {
            bool success = false;
            string err = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<MallQueueConfig>(postData, settings);
                    if (model != null)
                    {
                        var entity = await mallQueueConfigRepo.GetAsync(x => x.ID == model.ID);
                        if (entity != null)
                        {
                            var oldomcc = entity.ToBsonDocument();

                            entity.IsQueueUp = model.IsQueueUp;
                            entity.QueuePlatForm = model.QueuePlatForm;
                            entity.IsBook = model.IsBook;
                            entity.IsOrderDishes = model.IsOrderDishes;
                            entity.UpdateTime = DateTime.Now;
                            entity.UpdatorID = Identity.CMSUser.ID;
                            entity.Updator = Identity.CMSUser.Name;
                            entity.OrderRules = model.OrderRules;
                            await mallQueueConfigRepo.UpdateAsync(x => x.ID == model.ID, entity, oldomcc);
                            success = true;
                        }
                        else//add
                        {
                            model.CreateTime = model.UpdateTime = DateTime.Now;
                            model.Creator = model.Updator = Identity.CMSUser.Name;
                            model.CreatorID = model.UpdatorID = Identity.CMSUser.ID;
                            await mallQueueConfigRepo.InsertAsync(model);
                            success = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = success, err = "操作失败，请重试！" });
            }


            return Json(new { success = success });
        }

        /// <summary>
        /// 商家排号列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public async Task<ActionResult> ShopQueueUpConfigList(long mallID)
        {
            ViewBag.Type = 1;
            return await ShopCateringConfigList(mallID);
        }

        /// <summary>
        /// 商家订座列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public async Task<ActionResult> ShopBookConfigList(long mallID)
        {
            ViewBag.Type = 2;
            return await ShopCateringConfigList(mallID);
        }
        /// <summary>
        /// 商家点菜列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CateringView)]
        public async Task<ActionResult> ShopOrderDishesConfigList(long mallID)
        {
            ViewBag.Type = 3;
            return await ShopCateringConfigList(mallID);
        }

        [NonAction]
        public async Task<ActionResult> ShopCateringConfigList(long mallID)
        {
            var category = await mallCategoryRepo.GetList(mallID, pageSize: 0);
            var cateringCategory = category.Where(m => m.CategoryType == 1).ToList();
            var list = new List<Tuple<long, string>>();
            foreach (var item in cateringCategory)
            {
                var parent = category.FirstOrDefault(m => m.Code == item.ParentID);
                list.Add(new Tuple<long, string>(item.Code, (parent == null ? "" : parent.Name) + "_" + item.Name));
            }
            ViewBag.CategoryOptions = list;
            return View("ShopCateringConfigList");
        }

        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public async Task<ActionResult> ShopQueueUpConfigListView(long mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, string jsFunc = "", int pageIndex = 1, int pageSize = 20, bool? isOrderDishes = null)
        {
            return await ShopCateringConfigListView(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, jsFunc, pageIndex, pageSize, 1, isOrderDishes);
        }

        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public async Task<ActionResult> ShopBookConfigListView(long mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, string jsFunc = "", int pageIndex = 1, int pageSize = 20, bool? isOrderDishes = null)
        {
            return await ShopCateringConfigListView(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, jsFunc, pageIndex, pageSize, 2, isOrderDishes);
        }

        [CheckPermission(PermissionList.CateringView)]
        public async Task<ActionResult> ShopOrderDishesConfigListView(long mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, string jsFunc = "", int pageIndex = 1, int pageSize = 20, bool? isOrderDishes = null)
        {
            return await ShopCateringConfigListView(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, jsFunc, pageIndex, pageSize, 3, isOrderDishes);
        }

        [NonAction]
        public async Task<ActionResult> ShopCateringConfigListView(long mallID, string shopName, long? categoryID = null, bool? isBindThirdParty = null, bool? isqueueUp = null, int queueUpqulification = 0, bool? hasQueueUpBonusSetting = null, bool? isVipQueueUp = null, int vipQueueUpqulification = 0, bool? hasVipQueueUpBonusSetting = null, bool? isbook = null, int bookqulification = 0, bool? hasBookBonusSetting = null, string jsFunc = "", int pageIndex = 1, int pageSize = 20, int businessType = 1, bool? isOrderDishes = null)
        {
            long count = 0;
            bool syncData = pageIndex == 1;
            var mallQueueConfig = await mallQueueConfigRepo.GetAsync(x => x.MallID == mallID);
            if (mallQueueConfig == null)
            {
                var model = new Entity.MallQueueConfig();
                model.CreateTime = DateTime.Now;
                model.Creator = Identity.CMSUser.Name;
                model.CreatorID = Identity.CMSUser.ID;
                model.MallID = mallID;
                model.QueuePlatForm = QueuePlatForm.MeiWeiBuYongDeng;
                await mallQueueConfigRepo.InsertAsync(model);
                mallQueueConfig = model;
            }

            var dict = new Dictionary<QueuePlatForm, string>() { { QueuePlatForm.MeiWeiBuYongDeng, "美味不用等" } };


            if (syncData)
            {
                var shopList = await shopRepo.GetCateringShopListAsync(mallID);
                foreach (var item in shopList)
                {
                    //如果商户类型不是餐饮则把状态改为删除
                    if (item.ShopType != ShopType.Restaurant)
                    {
                        await shopCateringConfigRepo.UpdateStatus(mallID, item.ID, Status.Deleted);
                        continue;
                    }


                    var model = await shopCateringConfigRepo.Get(mallID, item.ID);
                    var thirdID = await thirdPartyShopCodeRepositoryAsync.GetByShopID(mallID, item.ID, mallQueueConfig.QueuePlatForm.GetDesc());

                    if (model == null)
                    {
                        model = new ShopCateringConfig();
                        model.CreateTime = DateTime.Now;
                        model.MallID = mallID;
                        model.Creator = "System";
                    }

                    model.Status = item.Status;
                    model.ShopName = item.Name;
                    model.CategoryName = item.CommercialTypeName + "_" + item.SubCommercialTypeName;
                    model.CategoryID = item.SubCommercialTypeID;
                    model.ShopID = item.ID;
                    if (thirdID != null)
                    {
                        model.ThirdPartyShopID = thirdID.ThirdPartyCode;
                        model.ThirdPartyName = "平台_" + dict[mallQueueConfig.QueuePlatForm];
                    }
                    else
                    {
                        model.ThirdPartyShopID = null;
                        model.ThirdPartyName = null;
                    }

                    await shopCateringConfigRepo.UpdateOrInsertOne(mallID, item.ID, model);
                }
            }

            count = await shopCateringConfigRepo.GetCount(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, isOrderDishes);
            ViewBag.list = await shopCateringConfigRepo.GetList(mallID, shopName, categoryID, isBindThirdParty, isqueueUp, queueUpqulification, hasQueueUpBonusSetting, isVipQueueUp, vipQueueUpqulification, hasVipQueueUpBonusSetting, isbook, bookqulification, hasBookBonusSetting, pageIndex, pageSize, isOrderDishes);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.Type = businessType;
            return View("ShopCateringConfigListView");
        }

        /// <summary>
        /// 启用/禁用
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="status"></param>
        /// <param name="itemID">1-排号，2-VIP排号，3-订座</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CateringEdit)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp, ServiceMarketPermissionList.Plugin_Book)]
        public async Task<JsonResult> ChangeStatus(long mallID, long shopId, bool status, int itemID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var field = string.Empty;
            switch (itemID)
            {
                case 1: field = "IsQueueUp"; break;
                case 2: field = "IsVIPQueueUp"; break;
                case 3: field = "IsBook"; break;
                case 4: field = "IsOrderDishes"; break;
            }
            if (itemID == 1 || itemID == 2)
                await shopCateringConfigRepo.FindOneAndUpdateAsync(x => x.ShopID == shopId && x.MallID == mallID, u => u.Set(field, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name).Set(x => x.QueueUpUpdateTime, DateTime.Now).Set(x => x.QueueUpUpdator, Identity.CMSUser.Name).Set(x => x.QueueUpUpdatorID, Identity.CMSUser.ID), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            else if (itemID == 3)
                await shopCateringConfigRepo.FindOneAndUpdateAsync(x => x.ShopID == shopId && x.MallID == mallID, u => u.Set(field, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name).Set(x => x.BookUpdateTime, DateTime.Now).Set(x => x.BookUpdator, Identity.CMSUser.Name).Set(x => x.BookUpdatorID, Identity.CMSUser.ID), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            else if (itemID == 4)
                await shopCateringConfigRepo.FindOneAndUpdateAsync(x => x.ShopID == shopId && x.MallID == mallID, u => u.Set(field, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name).Set(x => x.OrderDishesUpdateTime, DateTime.Now).Set(x => x.OrderDishesUpdator, Identity.CMSUser.Name).Set(x => x.OrderDishesUpdatorID, Identity.CMSUser.ID), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            success = true;

            return Json(new { success = success, err = err });
        }

        /// <summary>
        /// 启用/禁用
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="status"></param>
        /// <param name="itemID">1-排号，2-VIP排号，3-订座</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CateringEdit)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp, ServiceMarketPermissionList.Plugin_Book)]
        public async Task<JsonResult> ChangeStatusBatch(long mallID, string shopIds, bool status, int itemID)
        {
            bool success = false;
            string err = "错误，操作失败！";

            var field = string.Empty;
            var shops = shopIds.Split(',');
            switch (itemID)
            {
                case 1: field = "IsQueueUp"; break;
                //case 2: field = "IsVIPQueueUp"; break;
                case 3: field = "IsBook"; break;
                case 4: field = "IsOrderDishes"; break;
            }

            var shopIDs = shops.Select(y => long.Parse(y));

            if (itemID == 1 || itemID == 2)
                await shopCateringConfigRepo.UpdateManyAsync(x => shopIDs.Contains(x.ShopID) && x.MallID == mallID, Builders<ShopCateringConfig>.Update.Set(field, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name).Set(x => x.QueueUpUpdateTime, DateTime.Now).Set(x => x.QueueUpUpdator, Identity.CMSUser.Name).Set(x => x.QueueUpUpdatorID, Identity.CMSUser.ID), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            else if (itemID == 3)
                await shopCateringConfigRepo.UpdateManyAsync(x => shopIDs.Contains(x.ShopID) && x.MallID == mallID, Builders<ShopCateringConfig>.Update.Set(field, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name).Set(x => x.BookUpdateTime, DateTime.Now).Set(x => x.BookUpdator, Identity.CMSUser.Name).Set(x => x.BookUpdatorID, Identity.CMSUser.ID), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            else if (itemID == 4)
                await shopCateringConfigRepo.UpdateManyAsync(x => shopIDs.Contains(x.ShopID) && x.MallID == mallID, Builders<ShopCateringConfig>.Update.Set(field, status).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.UpdatorID, Identity.CMSUser.ID).Set(x => x.Updator, Identity.CMSUser.Name).Set(x => x.OrderDishesUpdateTime, DateTime.Now).Set(x => x.OrderDishesUpdator, Identity.CMSUser.Name).Set(x => x.OrderDishesUpdatorID, Identity.CMSUser.ID), mallID, Identity.CMSUser.ID, Identity.CMSUser.Name);

            success = true;

            return Json(new { success = success, err = err });
        }

        [CheckPermission(PermissionList.CateringEdit)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public async Task<ActionResult> ShopQueueUpConfigEdit(long id, long shopID, long mallID)
        {
            ViewBag.Type = 1;
            ViewBag.DefaultPeopleCount = defaultPeopleCount;
            return await ShopCateringConfigEdit(id, shopID, mallID);
        }

        [CheckPermission(PermissionList.CateringEdit)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public async Task<ActionResult> ShopBookConfigEdit(long id, long shopID, long mallID)
        {
            ViewBag.Type = 2;
            ViewBag.DefaultPeopleCount = defaultPeopleCount;
            return await ShopCateringConfigEdit(id, shopID, mallID);
        }

        [NonAction]
        public async Task<ActionResult> ShopCateringConfigEdit(long id, long shopID, long mallID)
        {
            var model = new ShopCateringConfig();
            var cardList = MemberCardConfigBusiness.GetMemberCardConfigList(mallID);
            ViewBag.MemberCardConfigList = cardList;
            model = await shopCateringConfigRepo.GetAsync(id);
            ViewBag.entity = model;
            ViewBag.mallID = mallID;
            return View("ShopCateringConfigEdit");
        }

        [CheckPermission(PermissionList.CateringEdit)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public async Task<JsonResult> DoShopQueueUpConfigEdit(ShopCateringConfig postData)
        {
            return await DoShopCateringConfigEdit(postData, 1);
        }

        [CheckPermission(PermissionList.CateringEdit)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public async Task<JsonResult> DoShopBookConfigEdit(ShopCateringConfig postData)
        {
            return await DoShopCateringConfigEdit(postData, 2);
        }


        [NonAction]
        public async Task<JsonResult> DoShopCateringConfigEdit(ShopCateringConfig postData, int type = 1)
        {
            bool success = false;
            string err = string.Empty;
            var entity = await shopCateringConfigRepo.GetAsync(postData.ID);

            if (!CommonBLL.IsVipQueue(postData.MallID))
            {
                postData.IsVIPQueueUp = false;
            }
            if (entity != null)
            {
                var oldomcc = entity.ToBsonDocument();
                if (type == 1)
                {
                    entity.IsQueueUp = postData.IsQueueUp;
                    entity.QueueUpQualification = postData.QueueUpQualification;
                    entity.QueueUpQualification.HasMobile = true;

                    entity.QueueUpBonusSetting = postData.QueueUpBonusSetting;
                    entity.QueueUpNotice = postData.QueueUpNotice;
                    entity.QueueUpGuide = postData.QueueUpGuide;
                    entity.QueueUnit = postData.QueueUnit;
                    entity.IsHidePeopleNum = postData.IsHidePeopleNum;
                    entity.LineUpPeopleCount = postData.LineUpPeopleCount;

                    entity.VIPQueueUnit = postData.VIPQueueUnit;
                    entity.IsVipHidePeopleNum = postData.IsVipHidePeopleNum;
                    entity.VipLineUpPeopleCount = postData.VipLineUpPeopleCount;
                    entity.IsVIPQueueUp = postData.IsVIPQueueUp;
                    entity.VIPQueueUpQualification = postData.VIPQueueUpQualification;
                    entity.VIPQueueUpBonusSetting = postData.VIPQueueUpBonusSetting;
                    entity.VIPQueueUpNotice = postData.VIPQueueUpNotice;
                    entity.VIPQueueUpGuide = postData.VIPQueueUpGuide;
                    entity.VIPQueueUpQualification.HasMobile = true;

                    entity.QueueUpUpdateTime = DateTime.Now;
                    entity.QueueUpUpdatorID = Identity.CMSUser.ID;
                    entity.QueueUpUpdator = Identity.CMSUser.Name;
                    if (!postData.IsQueueUp)
                    {
                        entity.IsVIPQueueUp = false;
                    }
                    if (entity.IsVIPQueueUp)
                    {
                        var openFlag = await Mc.Catering.Client.APIClient.GetInstance.OpenVIP(new Catering.ClientApp.Service.ContractModel.OpenVipRequest
                        {
                            MallID = entity.MallID,
                            ShopID = entity.ShopID,
                            Type = 1
                        });
                        if (openFlag.Code == 0)
                        {
                            return Json(new { success = false, err = openFlag.Message });
                        }
                    }
                }
                else if (type == 2)
                {
                    entity.IsBook = postData.IsBook;
                    entity.BookQualification = postData.BookQualification;
                    entity.BookBonusSetting = postData.BookBonusSetting;
                    entity.BookNotice = postData.BookNotice;
                    entity.BookGuide = postData.BookGuide;
                    entity.BookPeopleCount = postData.BookPeopleCount;

                    entity.BookUpdateTime = DateTime.Now;
                    entity.BookUpdatorID = Identity.CMSUser.ID;
                    entity.BookUpdator = Identity.CMSUser.Name;
                }
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = Identity.CMSUser.ID;
                entity.Updator = Identity.CMSUser.Name;
                await shopCateringConfigRepo.UpdateAsync(m => m.ID == postData.ID, entity, oldomcc);
                success = true;
            }
            else
            {
                err = "更新的数据不存在";
            }

            return Json(new { success = success, err = err });
        }



        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public async Task<ActionResult> BookList(long mallID)
        {
            var shop = await shopRepo.GetListAsync(m => m.MallID == mallID && m.Status != Status.Deleted, null, m => m.Rank, SortType.Descending);
            ViewBag.ShopList = shop;
            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public async Task<ActionResult> BookListView(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, BookStatus? status, string jsFunc = "", int pageIndex = 1, int pageSize = 20)
        {
            var task1 = bookRepo.GetCount(mallID, shopID, userId, startdate, enddate, status);
            var task2 = bookRepo.GetList(mallID, shopID, userId, startdate, enddate, status, pageIndex, pageSize);

            await Task.WhenAll(task1, task2);

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)task1.Result, jsFunc + "({0})");
            ViewBag.list = task2.Result;
            return View();
        }

        private static DataTable GetExcelDataTable(IEnumerable<Book> bookList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("订单ID", typeof(string));
            dt.Columns.Add("预订人数", typeof(string));
            dt.Columns.Add("预订时间", typeof(string));
            dt.Columns.Add("订单创建时间", typeof(string));
            dt.Columns.Add("订单状态", typeof(string));
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("联系人", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("联系人性别", typeof(string));

            if (bookList != null)
            {
                foreach (var book in bookList)
                {
                    DataRow dr = dt.NewRow();
                    dr["商户ID"] = book.ShopID.ToString();
                    dr["商户名称"] = book.ShopName;
                    dr["订单ID"] = book.ShopBookID.ToString();
                    dr["预订人数"] = book.PeopleNumber.ToString();
                    dr["预订时间"] = book.BookingTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["订单创建时间"] = book.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    var status = "";
                    switch (book.Status)
                    {
                        case Mc.Mall.Enum.Restaurant.BookStatus.Confirm: status = "已确认"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Untreated: status = "未处理"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Eated: status = "已就餐"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.UnEated: status = "未就餐"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Canceled: status = "已取消"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Reserved: status = "留座"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Eating: status = "就餐中"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Refused: status = "商户拒绝"; break;
                        case Mc.Mall.Enum.Restaurant.BookStatus.Processing: status = "未处理"; break;
                    }

                    dr["订单状态"] = status;
                    dr["用户ID"] = book.UID.ToString();
                    dr["联系人"] = book.Name;
                    dr["手机号"] = book.Phone;
                    dr["联系人性别"] = book.Gender == GenderType.Male ? "男" : "女";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_Book)]
        public JsonResult ExportBookRecordData(long mallID, long shopID, string userId, DateTime? startdate, DateTime? enddate, BookStatus? status)
        {
            Task.Run(async () =>
            {
                var count = await bookRepo.GetCount(mallID, shopID, userId, startdate, enddate, status);

                if (count > 0)
                {
                    var filter = new { MallID = mallID, ShopID = shopID, UserId = userId, StartDate = startdate, EndDate = enddate, Status = status };

                    ExportExcel exportexcel = new ExportExcel();
                    exportexcel.UID = Identity.CMSUser.ID;
                    exportexcel.MallID = mallID;
                    exportexcel.ExportExcelType = ExportExcelType.BookList;
                    exportexcel.FilterExp = JsonConvert.SerializeObject(filter);
                    exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                    exportexcel.ExportInTime = DateTime.Now;
                    await exportExcelRepo.InsertAsync(exportexcel);

                    try
                    {
                        string folder = "/Temp/BookList/";
                        int pageSize = 10000;
                        int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pageSize));
                        var list = await bookRepo.GetList(mallID, shopID, userId, startdate, enddate, status, 1, pageSize);
                        if (list != null && list.Any())
                        {
                            //导出Excel文件
                            var title = "订座明细列表";
                            DateTime dt = DateTime.Now;
                            string filePath = Server.MapPath("~" + folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel(GetExcelDataTable(list), filePath, fileName);

                            var tempid = list[list.Count - 1].ID;

                            for (int i = 1; i < pagecount; i++)
                            {
                                var _list = await bookRepo.GetList(mallID, shopID, userId, startdate, enddate, status, 1, pageSize, tempid);
                                if (_list != null && _list.Count() > 0)
                                {
                                    int index = i + 1;
                                    string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + index + "].xls";
                                    Mc.Web.Util.ExcelHelper.ExportExcel(GetExcelDataTable(_list), filePath, _fileName);

                                    tempid = _list[_list.Count() - 1].ID;
                                }
                                else
                                {
                                    break;
                                }
                            }

                            if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                            {
                                string errStr = "";
                                bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                                if (!issure)
                                {
                                    var itemDesc = "压缩文件出错";
                                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                    //return JsonResult(new { success = false, mess = "导出失败，请重试" });
                                }
                                //删除临时导出目录
                                if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                                {
                                    System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                                }
                                var path = Server.MapPath("~/Temp/BookList/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                                var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                                var uploadUrl = WebConfig.Site_Upload;
                                var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "PQRCode", path);
                                if (System.IO.File.Exists(path))
                                {
                                    System.IO.File.Delete(path);
                                }
                                if (string.IsNullOrEmpty(uploadResult.Item1))
                                {
                                    //修改下载地址以及状态
                                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                }
                                else
                                {
                                    //修改下载地址以及状态
                                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                                }
                            }
                            else
                            {
                                var itemDesc = "生成失败，异常原因：【服务器异常】";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                //return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                        }
                        else
                        {
                            ///return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    catch (Exception ex)
                    {
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                        //return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    //return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                }
            });
            return JsonResult(new { success = true, mess = "稍后查看下载结果" });
        }

        public ActionResult NoPermission()
        {
            return View();
        }


        [CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public async Task<ActionResult> QueueList(long mallID, long shopID = 0)
        {
            var shop = await shopRepo.GetListAsync(m => m.MallID == mallID && m.Status != Status.Deleted, null, m => m.Rank, SortType.Descending);
            ViewBag.ShopList = shop;
            ViewBag.mallID = mallID;
            ViewBag.ShopID = shopID;
            return View();
        }

        //[CheckPermission(PermissionList.CateringView)]
        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public async Task<ActionResult> QueueListView(long mallID,
            long shopID,
            string userId,
            DateTime? startdate,
            DateTime? enddate,
            TicketOrderStatus? orderStatus,
            int? vipStatus,
            string mobile,
            string jsFunc = "",
            int pageIndex = 1,
            int pageSize = 20)
        {
            var task1 = ticketRepo.GetCount(mallID, shopID, userId, startdate, enddate, orderStatus, vipStatus, mobile);
            var task2 = ticketRepo.GetList(mallID, shopID, userId, startdate, enddate, orderStatus, vipStatus, mobile, pageIndex, pageSize);

            await Task.WhenAll(task1, task2);

            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)task1.Result, jsFunc + "({0})");
            ViewBag.list = task2.Result;
            return View();
        }

        public async Task<ActionResult> TicketLogView(long tid)
        {
            var logList = await ticketLogRepo.GetLogListByTicketID(tid);
            return View(logList);
        }

        [CheckServiceMarketPermission(ServiceMarketPermissionList.Plugin_QueueUp)]
        public JsonResult ExportQueueRecordData(
            long mallID,
            long shopID,
            string userId,
            DateTime? startdate,
            DateTime? enddate,
            TicketOrderStatus? orderStatus,
            int? vipStatus,
            string mobile)
        {
            Task.Run(async () =>
            {
                var count = await ticketRepo.GetCount(mallID, shopID, userId, startdate, enddate, orderStatus, vipStatus, mobile);

                if (count > 0)
                {
                    var filter = new
                    {
                        MallID = mallID,
                        ShopID = shopID,
                        UserId = userId,
                        StartDate = startdate,
                        EndDate = enddate,
                        OrderStatus = orderStatus,
                        VipStatus = vipStatus,
                        Mobile = mobile
                    };

                    ExportExcel exportexcel = new ExportExcel();
                    exportexcel.UID = Identity.CMSUser.ID;
                    exportexcel.MallID = mallID;
                    exportexcel.ExportExcelType = ExportExcelType.QueueList;
                    exportexcel.FilterExp = JsonConvert.SerializeObject(filter);
                    exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                    exportexcel.ExportInTime = DateTime.Now;
                    await exportExcelRepo.InsertAsync(exportexcel);

                    try
                    {
                        string folder = "/Temp/QueueList/";
                        int pageSize = 10000;
                        int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pageSize));
                        var list = await ticketRepo.GetList(mallID, shopID, userId, startdate, enddate, orderStatus, vipStatus, mobile, 1, pageSize);
                        if (list != null && list.Any())
                        {
                            //导出Excel文件
                            var title = "排号订单列表";
                            DateTime dt = DateTime.Now;
                            string filePath = Server.MapPath("~" + folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel(GetQueueExcelDataTable(list), filePath, fileName);

                            if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                            {
                                string errStr = "";
                                bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                                if (!issure)
                                {
                                    var itemDesc = "压缩文件出错";
                                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                    //return JsonResult(new { success = false, mess = "导出失败，请重试" });
                                }
                                //删除临时导出目录
                                if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                                {
                                    System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                                }

                                var path = Server.MapPath("~/Temp/QueueList/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                                var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                                var uploadUrl = WebConfig.Site_Upload;
                                var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "PQRCode", path);
                                if (System.IO.File.Exists(path))
                                {
                                    System.IO.File.Delete(path);
                                }
                                if (string.IsNullOrEmpty(uploadResult.Item1))
                                {
                                    //修改下载地址以及状态
                                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl,  uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                }
                                else
                                {
                                    //修改下载地址以及状态
                                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                                }
                            }
                            else
                            {
                                var itemDesc = "生成失败，异常原因：【服务器异常】";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                //return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                        }
                        else
                        {
                            ///return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    catch (Exception ex)
                    {
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                        //return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    //return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                }
            });
            return JsonResult(new { success = true, mess = "稍后查看下载结果" });
        }
        private static DataTable GetQueueExcelDataTable(IEnumerable<Ticket> queueList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单单号", typeof(string));
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户名称", typeof(string));
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("排号时间", typeof(string));
            dt.Columns.Add("支付积分", typeof(string));
            dt.Columns.Add("订单状态", typeof(string));
            dt.Columns.Add("是否返还积分", typeof(string));
            dt.Columns.Add("排号人数", typeof(string));
            dt.Columns.Add("返还原因", typeof(string));
            dt.Columns.Add("排号类型", typeof(string));

            if (queueList != null)
            {
                foreach (var queue in queueList)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单单号"] = queue.ShopTicketID.ToString();
                    dr["商户ID"] = queue.ShopID.ToString();
                    dr["商户名称"] = queue.ShopName;
                    dr["用户ID"] = queue.UserID.ToString();
                    dr["手机号"] = queue.Mobile;
                    dr["排号时间"] = queue.TicketDate.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["支付积分"] = queue.BonusRecord.Bonus;
                    dr["订单状态"] = queue.OrderStatus.GetDesc();
                    dr["是否返还积分"] = queue.IsCancelReturnBonus ? "是" : "否";
                    dr["排号人数"] = queue.PeopleNum;
                    dr["返还原因"] = queue.BonusRecord.RevertRemark;
                    dr["排号类型"] = queue.IsVipQueue ? "VIP排号" : "普通排号";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
    }
}