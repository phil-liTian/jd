using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.Custom.Entity.ITC;
using Mc.Custom.MP.Business.ITC;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Member;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class XHJController : BaseController<XHJBusiness>
    {
        // GET: XHG
        [CheckPermission(PermissionList.XHGHomeGiftConfig)]
        public ActionResult HomeGiftsIndex(long mallid)
        {
            ViewBag.giftUrl = $"https://m.mallcoo.cn/a/gift/{mallid}/detail?gid={{giftid}}";
            return View();
        }
        [CheckPermission(PermissionList.XHGHomeGiftConfig)]
        public async Task<ActionResult> HomeGiftsList(long Mallid)
        {
            ViewBag.XHGHomeGifts = await baseBusiness.GetXHJHomeGifts(Mallid);
            return View();
        }

        [CheckPermission(PermissionList.XHGHomeGiftConfig)]
        public async Task<ActionResult> EnitHomeGifts(long mallid, long? id)
        {
            ViewBag.giftUrl = $"https://m.mallcoo.cn/a/gift/{mallid}/detail?gid={{giftid}}";
            XHGHomeGiftsConfig result = new XHGHomeGiftsConfig();

            if (id.HasValue)
            {
                result = await baseBusiness.GetXHJHomeGift(mallid, id.Value);
            }
            ViewBag.entity = result;
            return View();
        }

        [CheckPermission(PermissionList.XHGHomeGiftConfig)]
        public async Task<JsonResult> SaveHomeGifts(XHGHomeGiftsConfig entity)
        {
            var result = await baseBusiness.SaveXHJHomeGiftsConfig(entity);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        [CheckPermission(PermissionList.XHGHomeGiftConfig)]
        public async Task<JsonResult> DelHomeGifts(long mallid, long id)
        {
            var result = await baseBusiness.DelHomeGifts(mallid, id);
            return Json(new { success = result.Item1, message = result.Item2 });
        }
        #region 新鸿基 会员权益

        /// <summary>
        /// 卡级权益列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> MemberCardRights(long mallID)
        {
            ViewBag.mallID = mallID;

            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }

            return View();
        }
        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> MemberCardRightsListView(long mallId, string title,
            string jsFunc, int cardLevel = 0, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await baseBusiness.GetMemberCardRights(mallId, title, cardLevel, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }

        /// <summary>
        /// 权益配置页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> EditRights(long mallid, long? activityID)
        {
            //查询报名配置信息
            ViewBag.mallID = mallid;

            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallid
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }

            if (activityID.HasValue && activityID.Value > 0)
            {
                var applyConfig = await baseBusiness.GetMemberCardRightById(activityID.Value);
                return View(applyConfig);

            }
            return View(new Entity.ITC.XHJMemberCardRights());
        }


        /// <summary>
        /// 卡级权益列表-商户礼遇
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> MemberCardShopList(long mallID)
        {
            ViewBag.MallID = mallID;

            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }
            var shopIDs = await baseBusiness.GetShopIDList(mallID);
            if (shopIDs != null && shopIDs.Count > 0)
            {
                ViewBag.UnSelectShop = string.Join(",", shopIDs);
            }

            return View();
        }

        /// <summary>
        /// 商户礼遇  partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> MemberCardShopListView(long mallId, string name, string jsFunc, int cardLevel = 0, int pageIndex = 1, int pageSize = 10)
        {
            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }
            
            var listRet = await baseBusiness.GetCardShopList(mallId, name, cardLevel, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item1);
        }


        public ActionResult SelectShopView(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }


        /// <summary>
        /// 商户配置页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> EditShopDiscount(long mallID, long? id)
        {
            //查询报名配置信息
            ViewBag.MallID = mallID;

            var cardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });

            if (cardResult.Code == 1 && cardResult.Data != null)
            {
                ViewBag.CardLevelList = cardResult.Data;
            }

            if (id.HasValue && id.Value > 0)
            {
                var applyConfig = await baseBusiness.GetMemberCardShopById(id.Value);
                //查 商户详情
                var mallShop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                {
                    MallID = mallID,
                    ShopID = long.Parse(applyConfig.ShopID),
                   // IsIgoredStatus = true,
                });
                if (mallShop.Code == 1 && mallShop.Data != null)
                {
                    if (!string.IsNullOrWhiteSpace(mallShop.Data.FloorName))
                    {
                        applyConfig.AddressExt = $"{mallShop.Data.FloorName} ";
                    }
                    if (!string.IsNullOrWhiteSpace(mallShop.Data.DoorNo))
                    {
                        applyConfig.AddressExt = $"{mallShop.Data.DoorNo}";
                    }
                }

                return View(applyConfig);
            }
            return View(new Entity.ITC.XHJMemberCardShop());
        }

        #endregion

        #region 新鸿基 会员权益 数据处理

        [HttpPost]
        public async Task<JsonResult> ChangeMemberCardRightStatus(long mallID, long? id)
        {
            if (id.HasValue)
            {
                var inviteInfo = await baseBusiness.GetMemberCardRightById(id.Value);
                if (inviteInfo == null)
                {
                    return Json(new { success = false, err = "编辑的会员权益不存在" });
                }

                inviteInfo.UpdateTime = DateTime.Now;
                inviteInfo.UpdatorID = Identity.CMSUser.ID;
                inviteInfo.Updator = Identity.CMSUser.Name;

                await baseBusiness.UpdateXHJMemberCardRightsStatus(inviteInfo);

                return Json(new { success = true });

            }

            return Json(new { success = false });
        }

        /// <summary>
        /// 保存会员权益配置
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveRights(string formData, string cardListStr)
        {
            if (string.IsNullOrWhiteSpace(formData))
                return Json(new { success = false, err = "提交的数据为空" });
            if (string.IsNullOrWhiteSpace(cardListStr))
                return Json(new { success = false, err = "卡等级数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.ITC.XHJMemberCardRights>(formData);
                var cardList = JsonConvert.DeserializeObject<List<ClientUser.Service.ContractModel.MemberCardConfigModel>>(cardListStr);

                var cardModel = cardList.Find(x => x.CardLevel == (ClientUser.Enum.CardLevel)sumbited.CardLevel);
                if (cardModel != null)
                {
                    sumbited.CardID = cardModel.ID.ToString();
                    //sumbited.CardLevel = (int)cardModel.CardLevel;
                    sumbited.CardPhoto = cardModel.Photo;
                    sumbited.CardTitle = cardModel.Title;
                }
                else
                {
                    return Json(new { success = false, err = "卡等级数据为空" });
                }


                if (sumbited.ID > 0)
                {
                    sumbited.Updator = Identity.CMSUser.Name;
                    sumbited.UpdatorID = Identity.CMSUser.ID;
                    sumbited.UpdateTime = DateTime.Now;
                    await baseBusiness.UpdateRights(sumbited);
                }
                else
                {
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;
                    await baseBusiness.InsertRights(sumbited);
                }
  

                return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> IsHasShopList(long mallID, int cardLevel, long? id)
        {
            if (await baseBusiness.IsHasShopList(mallID, cardLevel, id))
            {
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        /// <summary>
        /// 保存商户礼遇
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveShopList(long mallID, string formData)
        {
            if (string.IsNullOrWhiteSpace(formData))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<List<Mc.Custom.Entity.ITC.XHJMemberCardShop>>(formData);

                foreach (var shopModel in sumbited)
                {
                    shopModel.MallID = mallID;
                    shopModel.Creator = Identity.CMSUser.Name;
                    shopModel.CreatorID = Identity.CMSUser.ID;
                    shopModel.CreateTime = DateTime.Now;

                    new Task(async () =>
                    {
                        await baseBusiness.InsertShopModel(shopModel);
                    }).Start();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        [HttpPost]
        public async Task<JsonResult> ChangeMemberCardShopStatus(long mallID, long? id)
        {
            if (id.HasValue)
            {
                var inviteInfo = await baseBusiness.GetMemberCardShopById(id.Value);
                if (inviteInfo == null)
                {
                    return Json(new { success = false, err = "编辑的商户不存在" });
                }

                inviteInfo.UpdateTime = DateTime.Now;
                inviteInfo.UpdatorID = Identity.CMSUser.ID;
                inviteInfo.Updator = Identity.CMSUser.Name;

                await baseBusiness.UpdateXHJMemberCardShopStatus(inviteInfo);

                return Json(new { success = true });

            }

            return Json(new { success = false });
        }



        /// <summary>
        /// 保存商户礼遇配置
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveShopDiscount(string formData)
        {
            if (string.IsNullOrWhiteSpace(formData))
                return Json(new { success = false, err = "提交的数据为空" });

            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.ITC.XHJMemberCardShop>(formData);


                if (sumbited.ID > 0)
                {
                    sumbited.Updator = Identity.CMSUser.Name;
                    sumbited.UpdatorID = Identity.CMSUser.ID;
                    sumbited.UpdateTime = DateTime.Now;
                    await baseBusiness.UpdateShopDiscount(sumbited);
                    return Json(new { success = true, aid = sumbited.ID });
                }

                return Json(new { success = false, err = "数据ID为空" });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion




        #region 直播间组件

        //首页
        public ActionResult GetXHGLiveConfigs(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public async Task<ActionResult> GetXHGLiveConfigTableListView(long mallID, string Title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var res = await baseBusiness.GetXHGLiveConfigList(mallID, Title, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(res.Item1);
        }
        //分页直播间
        [HttpPost]
        public ActionResult SelectLiveRoomsView(long mallID, int roomId, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.MallID = mallID;
            ViewBag.RoomId = roomId;
            var liteapp = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPageLiveinfoList(new Mallcoo.LiteApp.Service.ContractModel.DTO.PageLiveInfoListRequest
            {
                MallId = mallID,
            });
            List<PageLiveInfoListModelEntity> liveList = new List<PageLiveInfoListModelEntity>(); ;
            int totalCount = 0;
            if (liteapp.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
            {
                if (liteapp.Data != null && liteapp.Data.Data != null && liteapp.Data.Data.Count > 0)
                {
                    liveList = liteapp.Data.Data;
                    totalCount = (int)liteapp.Data.TotalCount;
                }
            }
            

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, totalCount, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(liveList);
        }
        public async Task<ActionResult> XHGLiveConfigEdit(long mallID, long aID)
        {

            ViewBag.MallID = mallID;
            var rooms = new List<XHGLiveRoom>();
            var result = new XHGLiveConfig();
            if (aID > 0)
            {
                result = await baseBusiness.GetXHGLiveConfigByID(aID);
                rooms.Add(result.Room);
                ViewBag.RoomList = rooms;
            }
            else
            {
                ViewBag.RoomList = rooms;
            }
            return View(result);
        }
        public async Task<JsonResult> UpdateXHGLiveConfigStatus(long aID = 0)
        {
            try
            {
                var config = await baseBusiness.GetXHGLiveConfigByID(aID);
                config.IsDel = true;
                config.UpdateTime = DateTime.Now;
                config.Updator = Identity.CMSUser.Name;
                config.UpdatorID = Identity.CMSUser.ID;
                await baseBusiness.UpdateXHGLiveConfigStatus(config);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        [HttpPost]
        public async Task<JsonResult> SaveXHGLiveConfig(XHGLiveConfig config)
        {
            try
            {
                config.CreateTime = DateTime.Now;
                config.Creator = Identity.CMSUser.Name;
                config.CreatorID = Identity.CMSUser.ID;
                var tuple = await baseBusiness.EditXHGLiveConfig(config);
                if (tuple.Item1)
                    return Json(new { success = true });
                return Json(new { success = false, err = tuple.Item2 });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

    }
}