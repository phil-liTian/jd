using Mallcoo.PMS.Client;
using Mc.Mall.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Filter;
using Mc.Tuan.MP.WebSite.Models.Model;
using Mc.Tuan.MP.WebSite.Models.Params.TuanAI;
using Mc.Tuan.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using SkyWalking.NetworkProtocol.V3;
using System;
using System.Linq;
using System.Net;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    /// <summary>
    ///团购
    /// </summary>
    public class TuanController : BaseController
    {
        #region 团购分类
        /// <summary>
        /// 分类列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_List)]
        public ActionResult CategoryList()
        {
            return View();
        }

        /// <summary>
        /// 分类列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_List)]
        public async Task<ActionResult> CategoryListView(string keyword, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await TuanBusiness.GetList(Identity.MallID, keyword, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.CategoryList = tuple.Item1;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 获取分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parentId">父id</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetCategorys(long mallID, long? parentId)
        {
            List<object> data = new List<object>();
            var categorys = await TuanBusiness.GetList(mallID, parentId);

            return Json(new { Categorys = categorys });
        }

        /// <summary>
        /// 分类编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_Edit)]
        public async Task<ActionResult> CategoryEdit(long? id)
        {
            if (id.HasValue)//编辑
            {
                var category = await TuanBusiness.GetCategoryByID(id.Value);
                ViewBag.Category = category;
            }

            return View();
        }

        /// <summary>
        /// 分类保存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floordata"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_Edit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> DoEditCategory(string formData, long mallID)
        {
            var flag = true;
            try
            {
                if (!IsCanOperate(mallID))
                {
                    return Json(new { success = false, err = "用户没有操作商场的权限" });
                }
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Category>(formData, settings);
                    if (model.MallId != mallID)
                    {
                        return Json(new { success = false, err = "商场与数据不匹配" });
                    }
                    if (model.ID > 0)//编辑
                    {
                        var category = await TuanBusiness.GetCategoryByID(model.ID);
                        category.Name = model.Name;
                        category.InList = model.InList;
                        category.Weight = model.Weight;
                        category.Image = model.Image;
                        category.Des = model.Des;
                        if (category.MallId != mallID)
                        {
                            return Json(new { success = false, err = "商场与数据不匹配" });
                        }
                        await TuanBusiness.UpdateCategory(category);
                    }
                    else//新增
                    {

                        await TuanBusiness.InsertCategory(model);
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
        /// 修改是否列表内显示
        /// </summary>
        /// <param name="id"></param>
        /// <param name="score"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_Edit)]
        public async Task<ActionResult> UpdateInList(long id, int inList)
        {
            var flag = false;

            try
            {
                await TuanBusiness.UpdateInList(id, inList);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_Edit)]
        public async Task<ActionResult> ChangeCategoryStatus(long id, Mall.Enum.Status status,long mallID)
        {
            var flag = false;

            try
            {
                if (!IsCanOperate(mallID))
                {
                    return Json(new { success = false, err = "用户没有操作商场的权限" });
                }
                var configEn = await TuanBusiness.GetCategoryByID(id: id);
                if (configEn != null && configEn.ID > 0)
                {
                    if(configEn.MallId != mallID)
                    {
                        return Json(new { success = false, err = "商场与数据不匹配" });
                    }
                }
                else
                {
                    return Json(new { success = false, err = "找不到分类数据" });
                }
                await TuanBusiness.ChangeCategoryStatus(id, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 验证分类下是否有已上架的团购
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_Edit)]
        public async Task<ActionResult> ValidateTuanOffers(long id, Mall.Enum.Status status)
        {
            var flag = false;

            try
            {
                flag = await TuanBusiness.ValidateTuanOffers(id, status);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 团购
        /// <summary>
        /// 团购列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_List)]
        public ActionResult TuanList()
        {
            return View();
        }

        /// <summary>
        /// 团购列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_List)]
        public async Task<ActionResult> TuanListView(long mallID, string beginTime, string endTime, string showBeginTime, string showEndTime, string keyword, string id, string category, string type, string enableShareProfit, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await TuanBusiness.GetList(mallID, beginTime, endTime, showBeginTime, showEndTime, keyword, id, category, type, enableShareProfit, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            //var s = tuple.Item1.Where((x, i) => tuple.Item1.FindIndex(z => z.Name == x.Name) == i);
            ViewBag.TuanList = tuple.Item1;
            ViewBag.CategoryList = tuple.Item3;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 查询团购列表--AI调用
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_List)]
        public async Task<JsonResult> GetTuanListByAI([FromBody]GetTuanListByAIRequest request)
        {
            var tuple = await TuanBusiness.GetList(request.MallId, request.BeginTime, request.EndTime, request.ShowBeginTime, request.ShowEndTime, request.Keyword, request.Id, request.Category, request.Type, request.EnableShareProfit, request.PageIndex, request.PageSize);
            return Json(new { Code = 1,data=tuple.Item1,cdata=tuple.Item3 });
        }
        /// <summary>
        /// 查询团购详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public async Task<JsonResult> GetTuanDetialByAI([FromBody] GetTuanDetialByAI request)
        {
            var tuple = await TuanBusiness.GetTuanByID(request.MallId, request.Id);
            var picUrl = "";
            if (tuple.Item1 != null && tuple.Item1.ID > 0)
            {
                picUrl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(tuple.Item1.BigImage, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
            }
            //Task<Tuple<TuanOffer, TuanDetail, List<GoodsInfo>>>
            return Json(new { Code = 1, data = tuple.Item1,data1=tuple.Item2, goodsdata = tuple.Item3,purl= picUrl });
        }

        /// <summary>
        /// 订单导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_List_Export)]
        public async Task<JsonResult> TuanExport(TuanListQueryModel tuanOffer)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.TuanList,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(tuanOffer),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = tuanOffer.MallID,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new { Code = 1, Message = "ok" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message });
            }
        }

        /// <summary>
        /// 团购编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public async Task<ActionResult> TuanEdit(long? id)
        {
            //"{\"MallID\":\"10008\",\"ID\":\"0\",\"Name\":\"自助餐\",\"Type\":\"1\",\"Category\":\"3\",\"CategoryId\":\"3\",\"Stock\":\"10\",\"BuyLimit\":\"1\",\"CanRefund\":\"true\",\"MarketPrice\":\"199\",\"Price\":\"99\",\"BeginTime\":\"2016-09-07 09:51\",\"EndTime\":\"2016-10-07 09:51\",\"BigImage\":\"mc/e5/1b/fb/56-6fcb-40b5-84ff-d1fdcfae3e84.png\",\"SmallImage\":\"mc/95/30/70/99-04ef-43e9-a86c-dfd33009a4e3.png\",\"Detail\":\"自助餐详情\",\"Readme\":\"自助餐须知\",\"ShowBeginTime\":\"2016-09-07 09:51\",\"ShowEndTime\":\"2016-10-07 09:51\",\"PreSaled\":\"100\",\"Weight\":\"1\",\"SharePicture\":\"mc/1e/73/1b/78-c7ca-48be-9652-9558fa2c38bf.png\",\"ShareTitle\":\"自助餐\",\"ShareContent\":\"自助餐1\",\"Remarks\":[{\"Text\":\"减100\",\"Order\":\"1\",\"Color\":\"\"}]}"
            //"[{\"CardVoucherTypeName\":\"代金券\",\"CardVoucherTypeID\":1,\"CardVoucherNo\":\"KQ10008201608300002\",\"Name\":\"1\",\"StoreCount\":100,\"CVRID\":276,\"Type\":1,\"Provide\":\"商场\",\"IsSupportPassword\":\"否\",\"ProvideShopList\":\"\"}]"

            //"{\"MallID\":\"10008\",\"ID\":\"0\",\"Name\":\"美食随便吃\",\"Type\":\"1\",\"Category\":\"1\",\"CategoryId\":\"1\",\"Stock\":\"5\",\"BuyLimit\":\"1\",\"MarketPrice\":\"399\",\"Price\":\"199\",\"BeginTime\":\"2016-09-21 10:38\",\"EndTime\":\"2016-10-21 10:38\",\"BigImage\":\"mc/93/bf/cb/de-2314-462f-b23c-81e1fba1d147.png\",\"SmallImage\":\"mc/b4/e5/23/84-b961-4c4b-95b1-c47d569c3699.png\",\"Detail\":\"abc\",\"Readme\":\"def\",\"ShowBeginTime\":\"2016-09-21\r\n 10:38\",\"ShowEndTime\":\"2016-10-21 10:38\",\"PreSaled\":\"50\",\"Weight\":\"0\",\"SharePicture\":\"mc/21/a8/5f/c2-c833-4754-8793-507167ed0fd6.png\",\"ShareTitle\":\"发现\",\"ShareContent\":\"返现\",\"CanRefund\":\"false\",\"Remarks\":[{\"Text\":\"减200\",\"Order\":\"1\"},{\"Text\":\"热\",\"Order\":\"2\"}]}"
            //"[{\"CardVoucherTypeName\":\"代金券\",\"CardVoucherTypeID\":1,\"CardVoucherNo\":\"KQ10008201609060001\",\"Name\":\"券名称（标题）\",\"StoreCount\":10,\"CVRID\":301,\"Type\":1,\"Provide\":\"商家\",\"IsSupportPassword\":\"否\",\"ProvideShopList\":\"小南国，沙县小吃，kids quest，辛巴克，\"}]"
            //"738*410"
            //"360*360"
            //"360*200"
            if (id.HasValue)//编辑
            {
                var res = await TuanBusiness.GetTuanByID(MallID, id.Value);
                var isUse = true;
                if(Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                {
                    if(Identity.CMSUser.MallIDList!= null && Identity.CMSUser.MallIDList.Count > 0)
                    {
                        try
                        {
                            if (!Identity.CMSUser.MallIDList.Contains(res.Item1.MallId))
                            {
                                var tuan1 = new TuanOffer();
                                tuan1.ShelfStatus = ShelfStatusType.ShelfOn;
                                //return new Tuple<TuanOffer, TuanDetail, List<GoodsInfo>>(tuan1, new TuanDetail(), new List<GoodsInfo>());
                                ViewBag.TuanOffer = tuan1;
                                ViewBag.TuanDetail = new TuanDetail();
                                ViewBag.GoodsInfoList = new List<GoodsInfo>();
                                isUse = false;
                            }
                        }
                        catch
                        {

                        }
                    }
                }
                if (isUse)
                {
                    ViewBag.TuanOffer = res.Item1;
                    ViewBag.TuanDetail = res.Item2;
                    ViewBag.GoodsInfoList = res.Item3;
                }
                try
                {
                    var tuanLogs = await TuanBusiness.GetTuanLog(id.Value);
                    ViewBag.TuanLogList = tuanLogs;
                    //C端团购详情地址
                    var linkUrl = WebConfig.TuanDetail_LinkUrl;
                    if (!string.IsNullOrEmpty(linkUrl))
                    {
                        Dictionary<string, string> inputParas = new Dictionary<string, string>();
                        inputParas.Add("mid", MallID.ToString());
                        inputParas.Add("tid", id.ToString());
                        linkUrl = CommonUtil.NormalizeDicPlaceholder(linkUrl, inputParas);
                    }
                    ViewBag.LinkUrl = linkUrl;
                }
                catch { }
                //var ot = res.Item1.Clone();
                //var oot = res.Item1;
                //res.Item1.BigPhotoID = 8;
            }
            var cardList = await TuanBusiness.GetMemberCardList(MallID);
            ViewBag.CardList = cardList;
            var globalconfig = await TuanBusiness.GetGlobalConfig(MallID);
            ViewBag.GlobalConfigInfo = globalconfig;
            var isOpenMembershipOnlyService = await TuanBusiness.GetIsOpenMembershipOnlyServiceAsync(MallID);
            ViewBag.IsOpenMembershipOnlyService = isOpenMembershipOnlyService;
            var isOpenPaiedGroupService = await TuanBusiness.GetIsOpenPaiedGroupServiceAsync(MallID);
            ViewBag.IsOpenPaiedGroupService = isOpenPaiedGroupService;
            ViewBag.IsCopyTuan = false;

            //付费会员等级
            var paidMembercardLevelList = await TuanBusiness.GetPaidMembersCardLevelList(MallID);
            ViewBag.PaidMembercardLevelList = paidMembercardLevelList;
            return View();
        }
        /// <summary>
        /// 团购编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public async Task<ActionResult> TuanCopy(long id)
        {
            //"{\"MallID\":\"10008\",\"ID\":\"0\",\"Name\":\"自助餐\",\"Type\":\"1\",\"Category\":\"3\",\"CategoryId\":\"3\",\"Stock\":\"10\",\"BuyLimit\":\"1\",\"CanRefund\":\"true\",\"MarketPrice\":\"199\",\"Price\":\"99\",\"BeginTime\":\"2016-09-07 09:51\",\"EndTime\":\"2016-10-07 09:51\",\"BigImage\":\"mc/e5/1b/fb/56-6fcb-40b5-84ff-d1fdcfae3e84.png\",\"SmallImage\":\"mc/95/30/70/99-04ef-43e9-a86c-dfd33009a4e3.png\",\"Detail\":\"自助餐详情\",\"Readme\":\"自助餐须知\",\"ShowBeginTime\":\"2016-09-07 09:51\",\"ShowEndTime\":\"2016-10-07 09:51\",\"PreSaled\":\"100\",\"Weight\":\"1\",\"SharePicture\":\"mc/1e/73/1b/78-c7ca-48be-9652-9558fa2c38bf.png\",\"ShareTitle\":\"自助餐\",\"ShareContent\":\"自助餐1\",\"Remarks\":[{\"Text\":\"减100\",\"Order\":\"1\",\"Color\":\"\"}]}"
            //"[{\"CardVoucherTypeName\":\"代金券\",\"CardVoucherTypeID\":1,\"CardVoucherNo\":\"KQ10008201608300002\",\"Name\":\"1\",\"StoreCount\":100,\"CVRID\":276,\"Type\":1,\"Provide\":\"商场\",\"IsSupportPassword\":\"否\",\"ProvideShopList\":\"\"}]"

            //"{\"MallID\":\"10008\",\"ID\":\"0\",\"Name\":\"美食随便吃\",\"Type\":\"1\",\"Category\":\"1\",\"CategoryId\":\"1\",\"Stock\":\"5\",\"BuyLimit\":\"1\",\"MarketPrice\":\"399\",\"Price\":\"199\",\"BeginTime\":\"2016-09-21 10:38\",\"EndTime\":\"2016-10-21 10:38\",\"BigImage\":\"mc/93/bf/cb/de-2314-462f-b23c-81e1fba1d147.png\",\"SmallImage\":\"mc/b4/e5/23/84-b961-4c4b-95b1-c47d569c3699.png\",\"Detail\":\"abc\",\"Readme\":\"def\",\"ShowBeginTime\":\"2016-09-21\r\n 10:38\",\"ShowEndTime\":\"2016-10-21 10:38\",\"PreSaled\":\"50\",\"Weight\":\"0\",\"SharePicture\":\"mc/21/a8/5f/c2-c833-4754-8793-507167ed0fd6.png\",\"ShareTitle\":\"发现\",\"ShareContent\":\"返现\",\"CanRefund\":\"false\",\"Remarks\":[{\"Text\":\"减200\",\"Order\":\"1\"},{\"Text\":\"热\",\"Order\":\"2\"}]}"
            //"[{\"CardVoucherTypeName\":\"代金券\",\"CardVoucherTypeID\":1,\"CardVoucherNo\":\"KQ10008201609060001\",\"Name\":\"券名称（标题）\",\"StoreCount\":10,\"CVRID\":301,\"Type\":1,\"Provide\":\"商家\",\"IsSupportPassword\":\"否\",\"ProvideShopList\":\"小南国，沙县小吃，kids quest，辛巴克，\"}]"
            //"738*410"
            //"360*360"
            //"360*200"
            var res = await TuanBusiness.GetTuanByID(MallID, id);
            res.Item1.ID = 0;
            res.Item2.ID = 0;
            res.Item1.ShelfStatus = ShelfStatusType.ShelfOff;
            //res.Item1.PaidMembersOnly = false;
            ViewBag.TuanOffer = res.Item1;
            ViewBag.TuanDetail = res.Item2;
            //ViewBag.GoodsInfoList = res.Item3;
            var cardList = await TuanBusiness.GetMemberCardList(MallID);
            ViewBag.CardList = cardList;
            var globalconfig = await TuanBusiness.GetGlobalConfig(MallID);
            ViewBag.GlobalConfigInfo = globalconfig;
            var isOpenMembershipOnlyService = await TuanBusiness.GetIsOpenMembershipOnlyServiceAsync(MallID);
            ViewBag.IsOpenMembershipOnlyService = isOpenMembershipOnlyService;
            var isOpenPaiedGroupService = await TuanBusiness.GetIsOpenPaiedGroupServiceAsync(MallID);
            ViewBag.IsOpenPaiedGroupService = isOpenPaiedGroupService;
            ViewBag.IsCopyTuan = true;

            //付费会员等级
            var paidMembercardLevelList = await TuanBusiness.GetPaidMembersCardLevelList(MallID);
            ViewBag.PaidMembercardLevelList = paidMembercardLevelList;
            return View("TuanEdit");
        }
        /// <summary>
        /// 团购保存
        /// </summary>
        /// <param name="formData">团购信息</param>
        /// <param name="couponData">券信息</param>
        /// <param name="bigImageWH">大图宽高 例：738*410</param>
        /// <param name="smallImageWH">小图宽高</param>
        /// <param name="shareImageWH">分享图片宽高</param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> DoEditTuan(string formData, string couponData, string bigImageWH, string smallImageWH, string shareImageWH, string hShareImageWH, int initVersion,long mallID)
        {
            var flag = true;
            try
            {
                if (!IsCanOperate(mallID))
                {
                    return Json(new { success = false, err = "用户没有操作商场的权限" });
                }

                if (!string.IsNullOrEmpty(formData))
                {
                    formData = WebUtility.UrlDecode(formData);
                    var tuan = JsonConvert.DeserializeObject<TuanOffer>(formData);
                    var td = JsonConvert.DeserializeObject<TuanDetail>(formData, settings);
                    var giList = JsonConvert.DeserializeObject<List<GoodsInfo>>(couponData, settings);
                    // tuan.Extended = new Dictionary<string, string>();
                    // tuan.ExpireAutoRefund = tuan.CanRefund && tuan.ExpireAutoRefund;
                    tuan.UpdateID = Identity.CMSUser.ID;
                    tuan.Updator = Identity.CMSUser.Name;//创建人
                    if (tuan.MallId != mallID)
                    {
                        return Json(new { success = false, err = "商场与数据不匹配" });
                    }
                    if (tuan.Extended == null)
                    {
                        tuan.Extended = new DynamicDictionary();
                    }
                    tuan.Extended.BigImageWH = bigImageWH;
                    tuan.Extended.SmallImageWH = smallImageWH;
                    tuan.Extended.ShareImageWH = shareImageWH;
                    tuan.Extended.InitVersion = initVersion;
                    tuan.Extended.HShareImageWH = hShareImageWH;

                    Dictionary<long, string> dic = null;
                    if (tuan.ID > 0)//编辑
                    {
                        dic = await TuanBusiness.UpdateTuan(tuan, td);
                    }
                    else//新增
                    {
                        tuan.IsUseScope = true;
                        tuan.IsOpenScope = true;
                        tuan.CouponRuleIdList = new List<long>();
                        tuan.ScopeType = 1;
                        tuan.TuanCoupons = new List<TuanCoupon>();
                        tuan.ShopIDList = new List<long>();

                        //tuan.Status = TuanStatus.Normal;
                        tuan.CreateID = Identity.CMSUser.ID;//创建人id
                        tuan.Creator = Identity.CMSUser.Name;//创建人
                        dic = await TuanBusiness.InsertTuan(tuan, td, giList);
                    }
                    var failResAdd = dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value);
                    if (failResAdd.Count > 0)
                    {
                        string err = "";
                        foreach (var t in failResAdd)
                        {
                            err += string.Format("投放的团购商品ID({0})失败：{1}；<br/>", t.Key, t.Value);
                        }
                        return Json(new
                        {
                            success = flag,//!flag,
                            err = err, //"该团购已被禁用<br/>" + err
                        });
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
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public async Task<ActionResult> ChangeStatus(long id, Mall.Enum.Status status,long mallID)
        {
            var flag = false;

            try
            {
                if (!IsCanOperate(mallID))
                {
                    return Json(new { success = false, err = "用户没有操作商场的权限" });
                }
                var tuanEn = await TuanBusiness.GetTuanByID(mallID: mallID, id: id);
                if (tuanEn != null && tuanEn.Item1 != null && tuanEn.Item1.ID > 0) {
                    if(tuanEn.Item1.MallId != mallID)
                    {
                        return Json(new { success = false, err = "商场与数据不匹配" });
                    }
                }
                else
                {
                    return Json(new { success = false, err = "查询团购失败" });
                }
                flag = await TuanBusiness.ChangeStatus(id, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 修改上下架状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public async Task<ActionResult> ChangeShelfStatus(List<long> ids, ShelfStatusType status)
        {
            var flag = true;

            try
            {
                var mallIDList = new List<long>();
                if(Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                {
                    mallIDList = Identity.CMSUser.MallIDList;
                }
                var errList = await TuanBusiness.ChangeShelfStatus(ids, status, Identity.CMSUser.ID, Identity.CMSUser.Name, mallIDList);
                if (errList.Count > 0)
                {
                    string err = "";
                    foreach (var t in errList)
                    {
                        err += string.Format("{0}<br/>", t);
                    }
                    return Json(new
                    {
                        success = false,
                        err = err
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 设置团购库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="stock"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        [HttpPost]
        public async Task<JsonResult> DoSetStock(long id, int stock, int initVersion)
        {
            var flag = true;
            try
            {
                Dictionary<long, string> dic = await TuanBusiness.UpdateTuanStock(id, stock, initVersion, Identity.CMSUser.ID, Identity.CMSUser.Name);
                var failResAdd = dic.Where(x => x.Value != "").ToDictionary(k => k.Key, v => v.Value);
                if (failResAdd.Count > 0)
                {
                    string err = "";
                    foreach (var t in failResAdd)
                    {
                        err += string.Format("投放的团购商品ID({0})失败：{1}；<br/>", t.Key, t.Value);
                    }
                    return Json(new
                    {
                        success = !flag,
                        err = err, //"该团购已被禁用<br/>" + err
                    });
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
        /// 团购编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public async Task<ActionResult> GetCardVoucher(long id)
        {
            var res = await TuanBusiness.GetTuanByID(MallID, id);
            //ViewBag.TuanOffer = res.Item1;
            //ViewBag.TuanDetail = res.Item2;
            ViewBag.GoodsInfoList = res.Item3;

            return View("CardVoucherView");
        }


        /// <summary>
        /// 设置排序权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="stock"></param>
        /// <param name="initVersion"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        [HttpPost]
        public async Task<JsonResult> doSetWeight(long id, int weight, int initVersion)
        {
            var flag = false;
            try
            {
                 flag = await TuanBusiness.UpdateTuanWeight(id, weight, initVersion, Identity.CMSUser.ID, Identity.CMSUser.Name);

            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }



        #endregion

        #region 全局设置
        /// <summary>
        /// 全局设置编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.globalConfig_Edit)]
        public async Task<ActionResult> GlobalConfigEdit(long? id)
        {
            //if (id.HasValue)//编辑
            //{
            var config = await TuanBusiness.GetGlobalConfig(MallID);
            ViewBag.GlobalConfig = config;
            //}
            var isOpenWxBusinessCircle = await TuanBusiness.CheckMallBusinessCirclePayChannelEnabled(MallID);
            ViewBag.IsOpenWxBusinessCircle = isOpenWxBusinessCircle;
            ViewBag.MallPlatformChannelPayAccounts= await TuanBusiness.GetMallPlatformChannelPayAccountList(MallID);

            //卡券核销配置地址
            var couponVerificateConfigLinkUrl = WebConfig.CouponVerificateConfig_LinkUrl;
            if (!string.IsNullOrEmpty(couponVerificateConfigLinkUrl))
            {
                Dictionary<string, string> inputParas = new Dictionary<string, string>();
                inputParas.Add("mid", MallID.ToString());
                couponVerificateConfigLinkUrl = CommonUtil.NormalizeDicPlaceholder(couponVerificateConfigLinkUrl, inputParas);
            }
            ViewBag.couponVerificateConfigLinkUrl = couponVerificateConfigLinkUrl;
            return View();
        }
        /// <summary>
        /// 全局设置保存
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.globalConfig_Edit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<ActionResult> DoGlobalConfigEdit(string formData,long mallID)
        {
            var flag = true;
            try
            {
                if(!IsCanOperate(mallID))
                {
                    return Json(new { success = false, err="用户没有操作商场的权限" });
                }
                if (!string.IsNullOrEmpty(formData))
                {
                    formData = WebUtility.UrlDecode(formData);
                    var model = JsonConvert.DeserializeObject<GlobalConfig>(formData, settings);

                    if(model.MallID != mallID)
                    {
                        return Json(new { success = false, err = "商场与数据不匹配" });
                    }

                    await TuanBusiness.InsertUpdateGlobalConfig(model);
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
        #endregion


        #region  删除团购



        [CheckPermission(TuanPermissionList.tuan_Edit)]
        [HttpPost]
        public async Task<JsonResult> IsHasSpellingGroups(long mallID, long tuanId)
        {
            var flag = false;
            try
            {
                flag = await TuanBusiness.IsHasSpellingGroups(mallID,tuanId);

            }
            catch (Exception ex)
            {
                return Json(new { success =false, err = ex.Message });
            }
            return Json(new { success = true,IsHas= flag });
        }


        #endregion


        #region  营销活动

        /// <summary>
        /// 营销活动列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.activity_Edit)]
        public ActionResult ActivityList()
        {
            return View();
        }

        /// <summary>
        /// 营销活动列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.activity_Edit)]
        public async Task<ActionResult> ActivityListView(string name, string type, string jsFunc,int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await TuanBusiness.GetActivityList(Identity.MallID, name, type, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.ActivityList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }
        /// <summary>
        /// 改变营销活动状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.activity_Edit)]
        public async Task<ActionResult> ChangeActivityStatus(long id,long mallId)
        {
            var flag = false;
            try
            {
                flag = await TuanBusiness.ChangeActivityStatus(id, Identity.CMSUser.ID, Identity.CMSUser.Name, mallId);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 活动编辑页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.activity_Edit)]
        public async Task<ActionResult> ActivityEdit(long? id)
        {
            if (id.HasValue&&id>0)//编辑
            {
                var tuple = await TuanBusiness.GetActivityByID(Identity.MallID, id.Value);
                ViewBag.TuanActivity = tuple.Item1;
            }
            return View();
        }

        /// <summary>
        /// 活动修改
        /// </summary>
        /// <param name="formData"></param>
        /// <param name="tuanData"></param>
        /// <param name="initVersion"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.activity_Edit)]
        //[ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> DoEditActivity(string formData, string tuanData, int initVersion)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    formData = WebUtility.UrlDecode(formData);
                    var activity = JsonConvert.DeserializeObject<TuanActivity>(formData);
 
                    var aiList = JsonConvert.DeserializeObject<List<TuanGoodsStateSubmitModel>>(tuanData, settings);
                    DateTime now = DateTime.Now;
                    activity.UpdateUserID = Identity.CMSUser.ID;
                    activity.Updator = Identity.CMSUser.Name;//创建人 
                    activity.UpdateTime = now;
                    if (activity.Extended == null)
                    {
                        activity.Extended = new DynamicDictionary();
                    }
                    activity.Extended.InitVersion = initVersion;

                    if (activity.ID > 0)//编辑
                    {
                        await TuanBusiness.UpdateActivity(activity, aiList);
                    }
                    else//新增
                    {
                        if (aiList.Count > 0)
                        {
                            activity.CreateUserID = Identity.CMSUser.ID;//创建人id
                            activity.Creator = Identity.CMSUser.Name;//创建人
                            activity.CreateTime = now;
                            activity.Status = TuanActivityStatus.Normal;
                            activity.GoodsJoinType = GoodsJoinActivityType.SpecifyJoined;
                            activity.GoodsNumber = aiList.Count;
                           var tupleInsert=  await TuanBusiness.InsertActivity(activity, aiList);
                            if (!tupleInsert.Item1)
                            {
                                return Json(new { success = !flag, err = tupleInsert.Item2 });
                            }
                        }
                        else
                        {
                            return Json( new{ success = !flag,err = "请添加商品信息" });
                        }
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
        /// 获取指定活动商品
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.activity_Edit)]
        public async Task<ActionResult> ActivityGoodsListView(long mallId,long? id)
        {
            long mallIdReq = Identity.MallID > 0 ? Identity.MallID : mallId;

            if (id.HasValue&&id>0)
            {
                var tuple = await TuanBusiness.GetActivityByID(Identity.MallID, id.Value);
                ViewBag.TuanList = tuple.Item2;
                ViewBag.CategoryList = tuple.Item3;
            }

            return View();
        }
        /// <summary>
        /// 选择团购商品列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetTuanGoodsList(string name, string type, long id, string jsFunc="", int pageIndex = 1, int pageSize = 10)
        {
            GetTuanGoosListResponse response = new GetTuanGoosListResponse();
            response.Data = new List<TuanActivityGoodsModel>();
            var tuanListInfo= new List<TuanActivityGoodsModel>();
            var tuple = await TuanBusiness.GetCanSelectTuanList(Identity.MallID, type, id, name, pageIndex, pageSize);
            var tuanList= tuple.Item1;
            var categoryList = tuple.Item3;
            TuanActivityGoodsModel tuanGoodsModel;
            foreach (var item in tuanList)
            {
                tuanGoodsModel = new TuanActivityGoodsModel();
                tuanGoodsModel.TuanID = item.ID;
                tuanGoodsModel.TuanName = item.Name;
                tuanGoodsModel.TuanStock = item.Stock;
                tuanGoodsModel.TuanTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm")+ "<br />"+item.EndTime.ToString("yyyy-MM-dd HH:mm");
                tuanGoodsModel.ShelfStatusDesc = item.ShelfStatus== ShelfStatusType.ShelfOn?"已上架":"已下架";
                tuanGoodsModel.TuanTypeName = item.Type.GetDesc();
                tuanGoodsModel.TuanPrice = item.Type == TuanType.Group ? item.GroupPrice : item.Price;
                tuanGoodsModel.CategoryName = categoryList.FirstOrDefault(x => x.ID == item.CategoryId) != null ? categoryList.FirstOrDefault(x => x.ID == item.CategoryId).Name : "";
                tuanGoodsModel.TuanStatusDesc = item.Status.GetDesc();
                tuanGoodsModel.TuanStatus = item.Status;
                tuanGoodsModel.ShelfStatus = item.ShelfStatus;
                tuanGoodsModel.TuanStartTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm");
                tuanGoodsModel.TuanEndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm");
                tuanListInfo.Add(tuanGoodsModel);
            }
            response.Data = tuanListInfo;
            response.Count = tuple.Item2;
            return Json(response);
        }


        #endregion

        #region 团购编辑保存分类
        /// <summary>
        /// 分类保存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="floordata"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.category_Edit)]
        [HttpPost]
        public async Task<JsonResult> SaveEditCategory(string formData)
        {
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Category>(formData, settings);
                    var categoryID = await TuanBusiness.AddCategory(model);
                    return Json(new { success = true, data = categoryID });
                }
                return Json(new { success = false,err="请填写分类数据后保存" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    err = ex.Message
                });
            }
        }
        #endregion
    }
}