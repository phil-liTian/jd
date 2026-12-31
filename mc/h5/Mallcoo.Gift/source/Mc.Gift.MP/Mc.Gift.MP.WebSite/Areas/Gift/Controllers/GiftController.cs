using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Gift.Entity;
using Mc.Gift.MP.Business;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Gift.Enum;
using System.Data;
using System.IO;
using Mc.Gift.Entity.Inner;
using System.Configuration;
using Mc.Gift.MP.WebSite.Areas.Gift.Models;
using Mc.Mall.Code;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class GiftController : BaseController
    {

        #region 礼品基础配置管理
        /// <summary>
        /// 礼品基础信息配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftConfig)]
        public async Task<ViewResult> GiftConfig(long mallID)
        {
            var config = await MallGiftConfigBusiness.GetMallGiftConfig(mallID);
            if (config == null)
            {
                var mall = MallBusiness.GetMall(mallID);
                if (mall != null)
                {
                    config = new MallGiftConfig();
                    config.MallID = mall.ID;
                    config.MallName = mall.Name;
                    config.IsHasCarousel = false;
                    config.IsUseBonusCoin = true;
                    config.CoinName = "积分";
                    config.SigleExchangeMaxCount = 1;
                    config.IsGiftTypeHavePhoto = false;
                    config.IsSupportExpress = false;
                }
            }
            return View(config);
        }

        /// <summary>
        /// 保存商场基础配置(type=1:基础配置；type=2：高级配置)
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        public async Task<JsonResult> SaveGiftConfig(string postData, string exchangeNotes,int? type)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            var hasCustomPageSize = CheckLoginUtil.IsHasPermission(PermissionList.CustomPageSize);
            var hasAIHelpWrite = CheckLoginUtil.IsHasPermission(PermissionList.AIHelpWrite);
            try
            {
                var model = JsonConvert.DeserializeObject<MallGiftConfig>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                var config = await MallGiftConfigBusiness.GetMallGiftConfig(model.MallID);
                if (config!=null)
                {
                    #region 编辑
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                    config.UpdateTime = DateTime.Now;
                    if (type == 1)//保存基础数据
                    {
                        config.IsHasCarousel = model.IsHasCarousel;
                        config.IsUseBonusCoin = model.IsUseBonusCoin;
                        config.CoinName = model.CoinName;
                        config.SigleExchangeMaxCount = model.SigleExchangeMaxCount;
                        config.IsGiftTypeHavePhoto = model.IsGiftTypeHavePhoto;
                        config.ExchangeNotes = exchangeNotes;
                        config.IsShowSellOut = model.IsShowSellOut;
                        config.IsExpiredReturnStock = model.IsExpiredReturnStock;
                        config.IsReturnStockAndFee = !model.IsExpiredReturnStock ? false : model.IsReturnStockAndFee;
                        config.IsOpenStockReminder = model.IsOpenStockReminder;
                        config.StockReminder = model.StockReminder;
                        config.IsArrivalNotice = model.IsArrivalNotice;
                        config.ShareContent = model.ShareContent;
                        config.IsShowCountdownByList = model.IsShowCountdownByList;
                        config.IsShowCountdown = model.IsShowCountdown;
                        config.IsCaptcha = model.IsCaptcha;
                        if (hasCustomPageSize)
                        {
                            config.PhotoSize = model.PhotoSize;
                            config.ThumbnailSize = model.ThumbnailSize;
                        }
                        if (hasAIHelpWrite) {
                            config.IsShowAIHelpWrite = model.IsShowAIHelpWrite;
                        }
                    }
                    else if (type == 2)//高级设置
                    {
                        config.PayType = model.PayType;
                        config.CouponType = model.CouponType;
                        config.ExchangeRate = model.ExchangeRate;
                        config.IsSupportExpress = model.IsSupportExpress;
                    }
                    await MallGiftConfigBusiness.Update(config);
                    return Json(new { success = true });
                    #endregion
                }
                #region 添加
                var addConfig = new MallGiftConfig()
                {
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                    CreateTime = DateTime.Now,
                    MallID = model.MallID,
                    MallName = model.MallName,
                };
                if (type == 1)//基础
                {
                    addConfig.IsHasCarousel = model.IsHasCarousel;
                    addConfig.IsUseBonusCoin = model.IsUseBonusCoin;
                    addConfig.CoinName = model.CoinName;
                    addConfig.SigleExchangeMaxCount = model.SigleExchangeMaxCount;
                    addConfig.IsGiftTypeHavePhoto = model.IsGiftTypeHavePhoto;
                    addConfig.ExchangeNotes = exchangeNotes;
                    addConfig.IsShowSellOut = model.IsShowSellOut;
                    addConfig.IsExpiredReturnStock = model.IsExpiredReturnStock;
                    addConfig.IsReturnStockAndFee = !model.IsExpiredReturnStock ? false : model.IsReturnStockAndFee;
                    addConfig.IsOpenStockReminder = model.IsOpenStockReminder;
                    addConfig.StockReminder = model.StockReminder;
                    addConfig.IsArrivalNotice = model.IsArrivalNotice;
                    addConfig.ShareContent = model.ShareContent;
                    addConfig.IsShowCountdownByList = model.IsShowCountdownByList;
                    addConfig.IsShowCountdown = model.IsShowCountdown;
                    addConfig.IsCaptcha = model.IsCaptcha;
                    if (hasCustomPageSize)
                    {
                        addConfig.PhotoSize = model.PhotoSize;
                        addConfig.ThumbnailSize = model.ThumbnailSize;
                    }
                    if (hasAIHelpWrite)
                    {
                        addConfig.IsShowAIHelpWrite = model.IsShowAIHelpWrite;
                    }
                    await MallGiftConfigBusiness.Add(addConfig);
                } else if (type==2)//高级设置
                {
                    addConfig.PayType = model.PayType;
                    addConfig.CouponType = model.CouponType;
                    addConfig.ExchangeRate = model.ExchangeRate;
                    addConfig.IsSupportExpress = model.IsSupportExpress;
                    addConfig.IsHasCarousel = false;
                    addConfig.IsUseBonusCoin = true;
                    addConfig.CoinName = "积分";
                    addConfig.SigleExchangeMaxCount = 1;
                    addConfig.IsGiftTypeHavePhoto = false;
                    addConfig.IsSupportExpress = false;
                    await MallGiftConfigBusiness.Add(addConfig);
                }
                #endregion
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        #endregion
        #region 礼品信息列表
        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftList)]
        public async Task<ActionResult> List(long mallID)
        {
            var giftConfig = await MallGiftConfigBusiness.GetMallGiftConfig(mallID);
            ViewBag.mallID = mallID;
            // 支付方式
            ViewBag.PayType = giftConfig?.PayType ?? GiftPayType.BonusPayment;
            // 是否支持物流
            ViewBag.IsSupportExpress = (giftConfig?.IsSupportExpress ?? false) ? 1 : 0;

            return View();
        }

        /// <summary>
        /// 礼品查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftList)]
        public async Task<PartialViewResult> ListView(long mallID, string keyword, string CateName, DateTime? StartTime, DateTime? EndTime, string jsFunc, GiftStatus? status, GiftPayType? payType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10, int IsSupportExpress = 0, bool? IsMPGift = null, GiftType? giftType = null)
        {
            try
            {
                if (EndTime.HasValue)
                {
                    EndTime = EndTime.Value.AddDays(1);
                }
                var list = GiftInfoBusiness.GetGiftInfoList(mallID, StartTime, EndTime, keyword, status, payType, sortBy, sortDirection, pageIndex, pageSize, CateName: CateName, IsMPGift: IsMPGift, giftType: giftType);
                var count = GiftInfoBusiness.GetGiftInfoListCount(mallID, StartTime, EndTime, keyword, status, payType, CateName: CateName, IsMPGift:IsMPGift, giftType: giftType);
                await Task.WhenAll(list, count);

                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
                ViewBag.MallID = mallID;
                ViewBag.SortBy = sortBy;
                ViewBag.sortDirection = sortDirection;
                ViewBag.IsSupportExpress = IsSupportExpress == 0 ? false : true;
                return PartialView(list.Result);
            }
            catch (Exception ex)
            {
                return PartialView(null);
            }
        }
        #endregion

        #region 新增/编辑礼品
        /// <summary>
        /// 礼品信息编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <param name="payType">支付方式 0：积分 1：混合</param>
        /// <param name="expressType">快递方式 0：自提 1：快递</param>
        /// <param name="p">1:复制礼品</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<ViewResult> Edit(long mallID, long? ID, int payType = 0, int expressType = 0,int p = 0)
        {
            ViewBag.mallID = mallID;
            ViewBag.SelectPayType = payType;
            ViewBag.GiftCategoryList = await GiftCategoryBusiness.GetGiftCategoryListByMallID(mallID);

            var memberCardConfigList = new List<MemberCardConfig>();

            // 2018年12月10日 增加付费会员 商场是否开通付费会员
            var isOpenVipCard = false;
            var vipConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
            {
                MallID = mallID
            });

            if (vipConfig.Code == 1)
            {
                isOpenVipCard = vipConfig.Data.IsGranted;
                if(vipConfig.Data.CardLevelList!=null)
                {
                    memberCardConfigList = vipConfig.Data.CardLevelList.Select(e => new MemberCardConfig
                    {
                        ID = e.ID,
                        IsVipCard = true,
                        MallID = mallID,
                        Icon = vipConfig.Data.LableUrl,
                        Title = $"{e.CardLevelName}({vipConfig.Data.Name})"
                    }).ToList();
                }
            }
            ViewBag.IsOpenVipCard = isOpenVipCard;

            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallID
            });
            if (cardConfigRes.Code == 1)
            {
                memberCardConfigList.AddRange(cardConfigRes.Data.Select(e => new MemberCardConfig
                {
                    ID = e.ID,
                    MallID = mallID,
                    Title = e.Title
                }).ToList());
            }
            ViewBag.MemberCardConfigList = memberCardConfigList;
            var giftConfig = await MallGiftConfigBusiness.GetMallGiftConfig(mallID);
            ViewBag.SingleExCount = 0;
            ViewBag.giftConfig = new MallGiftConfig();
            if (giftConfig!=null)
            {
                ViewBag.SingleExCount =  giftConfig.SigleExchangeMaxCount;
                ViewBag.giftConfig = giftConfig;
            }
            ViewBag.CopyGift = p;
            // 龙湖定制 false true
            ViewBag.IsLhCustom = 0;
            ViewBag.BaseDiscountCoreUrl = $"{ConfigurationManager.AppSettings["SiteDomain_MP"]}a/commpage/pay?mallID={mallID}&SceneID={ConfigurationManager.AppSettings["DiscountCoreSceneID"]}&BusiType={ConfigurationManager.AppSettings["DiscountCoreBusiType"]}{(ID.HasValue&& p != 1 ? "&BusinessID=" + ID : "")}";
            if (ID.HasValue)
            {
               
                if(p == 0)
                {
                    var opLogList = await GiftInfoOpLogBusiness.GetGiftInfoOpLogList(mallID, ID.Value);
                    ViewBag.OpLogList = opLogList;
                }
                var gift = await GiftInfoBusiness.GetGiftInfoDetail(ID.Value,mallID);
                // 更新券的有效期
                var coupons = new List<MutiVoucherCoupon>();
                var realSingleExCount = 0;
                if (gift.VoucherCoupon != null)
                {
                    // 计算最大兑换数量
                    realSingleExCount = 100;

                    coupons = new List<MutiVoucherCoupon> {
                       new MutiVoucherCoupon {
                           BeginTime = gift.VoucherCoupon.BeginTime,
                           CardVoucherRealID = gift.CardVoucherRealID,
                           Count = 1,
                           EndTime = gift.VoucherCoupon.EndTime,
                           ID = gift.VoucherCoupon.ID,
                           IsPwdForVerify = gift.VoucherCoupon.IsPwdForVerify,
                           JoinShopStr = gift.VoucherCoupon.JoinShopStr,
                           LockCount = gift.StockCount,
                           Name  = gift.VoucherCoupon.Name,
                           RuleNo = gift.VoucherCoupon.RuleNo,
                           StatuName =gift.VoucherCoupon.StatuName,
                           StoreCount = gift.VoucherCoupon.StoreCount,
                           StoreOverCount = gift.VoucherCoupon.StoreOverCount,
                           TypeName = gift.VoucherCoupon.TypeName,
                           Verification = gift.VoucherCoupon.Verification,
                           YXQ = gift.VoucherCoupon.YXQ
                       }
                    };
                }
                
                if (gift.VoucherCoupons != null)
                {
                    coupons = gift.VoucherCoupons;
                    // 计算数量
                    realSingleExCount = (int)Math.Floor((double)100 / gift.VoucherCoupons.Sum(e => e.Count));

                }
                if (coupons.Count > 0)
                {
                    

                    var CVRSearchList = coupons.Select(e => new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRSearch
                    {
                        MallID = gift.MallID.Value,
                        CVRID = long.Parse(e.ID)
                    }).ToList();
                    var couponDataList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam
                    {
                        CVRSearchList = CVRSearchList
                    });
                    couponDataList.Data.CVRModelList.ForEach(e =>
                    {

                        if (!string.IsNullOrEmpty(e.ExpDate))
                        {
                            if(gift.VoucherCoupon != null)
                            {
                                gift.VoucherCoupon.YXQ = e.ExpDate;
                                gift.VoucherCoupon.Name = e.Name;
                            }
                            else
                            {
                                var coupon = gift.VoucherCoupons.FirstOrDefault(f => e.RuleNo == f.RuleNo);
                                if (coupon!=null) {
                                    coupon.YXQ = e.ExpDate;
                                    if (e.ShopListDic != null)
                                    {
                                        coupon.JoinShopStr = String.Join("、", e.ShopListDic.Select(y => y.Value).ToList());
                                    }
                                    coupon.Name = e.Name;
                                }
                            }
                        }
                    });
                    // 更新券信息
                    await GiftInfoBusiness.UpdateGiftVoucherCoupon(gift);
                }


                if (gift.GiftType == GiftType.CRMGift)
                {
                    gift.ThirdStockCount = SyncGiftBusiness.GetGiftStock(gift.MallID.Value, gift.ItemNo);
                }
                if(p == 1)// 礼品复制
                {
                    gift.ID = 0;
                    gift.Status = GiftStatus.Freezed;
                    gift.VoucherCoupon = null;
                    gift.VoucherCoupons = null;
                    gift.CardVoucherRealID = "";
                    gift.CardVoucherRuleID = 0;
                    gift.DiscountCoreConfigInfoID = "";
                    gift.DiscountCoreId = "";
                    realSingleExCount = giftConfig?.SigleExchangeMaxCount??0;
                }
                if(realSingleExCount <= (giftConfig?.SigleExchangeMaxCount ?? 0))
                {
                    ViewBag.SingleExCount = realSingleExCount;
                }
                //if (memberCardConfigList != null && gift.MallCardTypeList != null && gift.MallCardTypeList.Count > 0)//变更卡级名称
                //{
                //    foreach (var item in gift.MallCardTypeList)
                //    {
                //        var newItem = memberCardConfigList.FirstOrDefault(x => x.ID == item.ID && x.IsVipCard == item.IsVipCard);
                //        if (newItem == null)
                //        {
                //            gift.MallCardTypeList.Remove(item);
                //        }
                //        else
                //        {
                //            item.Name = newItem.Title;
                //        }
                //    }

                //}
                if (memberCardConfigList!=null&&gift.DiscountPrices != null&& gift.DiscountPrices.Count>0)//变更卡级名称
                {

                    foreach (var item in gift.DiscountPrices)
                    {
                        var newItem = memberCardConfigList.FirstOrDefault(x => x.ID == item.ID && x.IsVipCard == item.IsVipCard);
                        if (newItem == null)
                        {
                           // gift.DiscountPrices.Remove(item);
                        }
                        else
                        {
                            item.Name = newItem.Title;
                        }
                    }
                }
                if (gift.ExpressType == ExpressType.Express)
                {
                    ViewBag.SingleExCount = (giftConfig?.SigleExchangeMaxCount ?? 0);
                    return View("E_Edit", gift);
                }
                return View(gift);
            }

            var CRMGiftNoCoupon = 0;
            var configSpecList = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigListAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = CommonBLL.IsPublished.ToLower() == "true" ? 10534 : 10008
            });
            if (configSpecList.Code == 1 && configSpecList.Data != null)
            {
                var LhCustomMids = configSpecList.Data.FirstOrDefault(e => e.ConfigKey == "Custom-Gift-MallIDS");
                if (LhCustomMids != null && LhCustomMids.ConfigValue.Replace("，", ",").Contains(mallID.ToString()))
                {
                    ViewBag.IsLhCustom = 1;
                }
                // 定制的券和编码
                ViewBag.LhCustomCouponID = (configSpecList.Data.FirstOrDefault(e => e.ConfigKey == (mallID + "-Custom-Gift-CouponID")))?.ConfigValue;
                ViewBag.LhCustomCouponNo = (configSpecList.Data.FirstOrDefault(e => e.ConfigKey == (mallID + "-Custom-Gift-CouponNo")))?.ConfigValue;
            }

            // 选择CRM礼品是否需要发券
            var crmGiftConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallID,
                ConfigKey = "CRM_Gift_No_Coupon"
            });
            if (crmGiftConfig.Code == 1 && crmGiftConfig.Data != null)
            {
                if (crmGiftConfig.Data.ConfigValue == "1")
                {
                    CRMGiftNoCoupon = 1;
                }
            }

            var giftN = new GiftInfo();
            giftN.ExchangeDesc = giftConfig == null ? "" : giftConfig.ExchangeNotes;
            giftN.CRMGiftNoCoupon = CRMGiftNoCoupon;
            // 支付方式
            ViewBag.PayType = giftConfig?.PayType ?? Enum.GiftPayType.BonusPayment;
            giftN.MallID = mallID;
            if (expressType == 1)
            {
                giftN.ExpressType = ExpressType.Express;
                return View("E_Edit", giftN);
            }
            return View(giftN);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="city"></param>
        /// <param name="limit"></param>
        /// <param name="isNormal"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetShopList(long mallId, string name, string city, int limit)
        {
            List<object> dataList = new List<object>();
            var shopCountRes = Mc.Mall.Client.APIClient.GetInstance.GetShopCount(new Mall.Service.ContractModel.GetShopCountRequest {
                MallID = mallId
            });
            var shopListRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest
            {
                MallID = mallId,
                Keyword = name
            });

            if (shopListRes.Code == 1 && shopListRes.Data != null)
            {
                foreach (var shop in shopListRes.Data)
                {
                    dataList.Add(new
                    {
                        ID = shop.ShopID,
                        Name = shop.ShopName,
                        ShopCode = shop.ShopCode,
                        Logo = string.IsNullOrEmpty(shop.Logo) ? shop.Photo : shop.Logo,
                    });
                }
            }

            return Json(new { total = shopCountRes.Data, shops = dataList });
        }


        public JsonResult GetThirdGiftList(long mallID, string name, int limit)
        {
            List<object> dataList = new List<object>();

            var ret = Mc.MallCardHelper.MallCardOutSideHelper.QueryGiftList(mallID);
            List<MallCardHelper.Entity.GiftDetail> list = new List<MallCardHelper.Entity.GiftDetail>();
            if (ret.m == 1)
            {
                var giftDetails = ret.d;
                if (giftDetails != null && giftDetails.Count >= 0 && !string.IsNullOrEmpty(name))
                {
                    list = giftDetails.Details.Where(e => e.Name.Contains(name)).Take(limit).ToList();
                }
                else
                {
                    list = giftDetails.Details.Take(limit).ToList();
                }
            }
            if (list != null)
            {
                foreach (var card in list)
                {
                    var remark = "";
                    if (!string.IsNullOrEmpty(card.Other))
                    {
                        try
                        {
                            var otherObj = JsonConvert.DeserializeObject<dynamic>(card.Other);
                            remark = otherObj?.PromotionID;
                        }
                        catch { }
                    }
                    dataList.Add(new
                    {
                        ID = card.Code,
                        Title = card.Name,
                        Point = card.Bonus,
                        StockCount = card.Qoh,
                        Remark = remark
                    });
                }
            }
            return Json(new { cards = dataList });
        }

        /// <summary>
        /// 礼品保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> SaveGift(string postData, string content, string desc,int CopyGift = 0)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                    //var HasPMS_GiftDiscountPrice = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.GiftDiscountPrice);
                    GiftInfo model = null;
                try
                {
                     model = JsonConvert.DeserializeObject<GiftInfo>(postData);
                }
                catch (Exception)
                {
                    return Json(new { success = false, message = "参数异常" });
                }
                
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                var checkImageRes=checkImage(model);
                if (!checkImageRes.Item1) {
                    return Json(new { success = false, message = checkImageRes.Item2 });
                }

                var giftInfoOpLog = new GiftInfoOpLog() { MallID = model.MallID.Value, OperatorID = Identity.CMSUser.ID, OperatorName = Identity.CMSUser.Name };
                if (!model.IsShowTakePlace)
                {
                    model.TakePlace = "";
                    model.IsNeedConfirmTakePlace = false;
                }
                if (model.ID > 0)
                {
                    var gift = await GiftInfoBusiness.GetGiftInfoDetail(model.ID,model.MallID.Value);
                    if (gift == null)
                    {
                        return Json(new { success = false, message = "参数错误，不存在该数据" });
                    }
                    giftInfoOpLog.GName = new ChangeModel { OriginValue = gift.Name, CurrentValue = model.Name };
                    giftInfoOpLog.GID = gift.ID;
                    giftInfoOpLog.GCategory = new ChangeModel { OriginValue = gift.GiftCategoryName, CurrentValue = model.GiftCategoryName };
                    giftInfoOpLog.GItemNo = new ChangeModel { OriginValue = gift.ItemNo, CurrentValue = model.ItemNo };
                    giftInfoOpLog.GOnLineTime = new ChangeModel { OriginValue = gift.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + gift.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), CurrentValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GLimitCount = new ChangeModel { OriginValue = gift.MaxChangeCount.ToString(), CurrentValue = model.MaxChangeCount.ToString() };
                    giftInfoOpLog.GRank = new ChangeModel { OriginValue = gift.OrderRank.ToString(), CurrentValue = model.OrderRank.ToString() };
                    giftInfoOpLog.GCardType = new ChangeModel { OriginValue = gift.MallCardTypeList != null ? string.Join(",", gift.MallCardTypeList.Select(e => e.Name)) : "", CurrentValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "" };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GMarketPrice = new ChangeModel { OriginValue = gift.MarketPrice?.ToString(), CurrentValue = model.MarketPrice?.ToString() };
                    giftInfoOpLog.GShowModel = new ChangeModel { OriginValue = gift.IsNotShowInGiftList ? "隐藏" : "展示", CurrentValue = model.IsNotShowInGiftList ? "隐藏" : "展示" };
                    giftInfoOpLog.GPrice = new ChangeModel { OriginValue = gift.PayMoney.ToString(), CurrentValue = model.PayMoney.ToString() };
                    var config = await MallGiftConfigBusiness.GetMallGiftConfig(gift.MallID.Value);
                    if (config != null&&config.IsCaptcha)
                    {
                        gift.IsCaptcha = model.IsCaptcha;
                    }

                    // 礼品名称
                    gift.Name = model.Name;
                    // 三方礼品库存
                    if (gift.GiftType == GiftType.CRMGift)
                    {
                        gift.ThirdStockCount = SyncGiftBusiness.GetGiftStock(gift.MallID.Value, gift.ItemNo);
                    }
                    // 礼品图片
                    //gift.Photo = model.Photo;
                    gift.Photo = model.Photos.FirstOrDefault();
                    gift.Photos = model.Photos;
                    // 礼品说明
                    gift.Content = content;
                    gift.IsHaveThumbnail = model.IsHaveThumbnail;
                    gift.Thumbnail = model.Thumbnail;
                    gift.OrderRank = model.OrderRank;
                    gift.MaxChangeCount = model.MaxChangeCount;
                    gift.UpdatorID = Identity.CMSUser.ID;
                    gift.Updator = Identity.CMSUser.Name;
                    gift.UpdateTime = DateTime.Now;
                    /// 礼品分类id
                    gift.GiftCategoryID = model.GiftCategoryID;
                    gift.GiftCategoryName = model.GiftCategoryName;

                    //gift.IsNeedCard = gift.IsNeedCard;
                    ///参与商场会员卡类型（编辑不可修改）
                    //gift.MallCardTypeList = gift.MallCardTypeList;
                    // 上架时间
                    gift.OnlineTime = model.OnlineTime;
                    // 下架时间
                    gift.OfflineTime = model.OfflineTime;
                    gift.ExchangeStartTime = model.ExchangeStartTime;
                    gift.ExchangeEndTime = model.ExchangeEndTime;
                    gift.IsMPGift = model.IsMPGift;
                    gift.IsMPGiftUseNow= model.IsMPGift ? model.IsMPGiftUseNow : false;
                    gift.IsOnlyMPGift = model.IsMPGift ? model.IsOnlyMPGift : false;
                    gift.MPPrice = model.IsMPGift ? model.MPPrice : 0;
                    gift.ExchangeDesc = desc;

                    gift.IsShowTakePlace = model.IsShowTakePlace;
                    gift.TakePlace = model.TakePlace;
                    gift.IsNeedConfirmTakePlace = model.IsNeedConfirmTakePlace;

                    gift.MarketPrice = model.MarketPrice;
                    gift.Remark = model.Remark;

                    gift.ItemNo = model.ItemNo;
                    if (gift.CardVoucherRuleID != model.CardVoucherRuleID)
                    {
                        gift.CardVoucherRuleID = model.CardVoucherRuleID;
                    }

                    gift.IsNotShowInGiftList = model.IsNotShowInGiftList;
                    gift.IsNotShowSellStock = model.IsNotShowSellStock;
                    //gift.PayType = model.PayType;
                    //gift.PayMoney = model.PayMoney;
                    gift.IsNeedVIPCard = model.IsNeedVIPCard;
                    gift.IsWheelPlanting = model.IsWheelPlanting;
                    gift.WheelPlantingRate = model.WheelPlantingRate;
                    gift.IsNewPeopleGift = model.IsNewPeopleGift;
                    gift.NewPeopleGiftRule = model.NewPeopleGiftRule;
                    // 同步礼品
                    if (gift.GiftType == Enum.GiftType.SyncGift)
                    {
                        string err = "";
                        if (!SyncGiftBusiness.CreateGift(gift.MallID.Value, gift.ItemNo, gift.Name, "卡券礼品", gift.OnlineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), gift.OfflineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), gift.Content, gift.Content, gift.StockCount, gift.StockCount, 0, gift.MaxChangeCount, gift.Bonus, out err))
                        {
                            model.Status = GiftStatus.Freezed;
                            await GiftInfoBusiness.Update(gift);
                            return Json(new { success = false, message = "同步礼品异常," + err });
                        }
                    }
                    if(!gift.IsHaveThumbnail)
                    {
                        gift.Thumbnail = "";
                    }
                    gift.ShareContent = model.ShareContent;
                    gift.IsShare = model.IsShare;
                    gift.IsRefund = model.IsRefund;
                    gift.RefundInfo = model.RefundInfo;
                    gift.Labels = model.Labels;
                    if (gift.Status == GiftStatus.Freezed)//等于冻结中都可以修改
                    {
                        gift.IsNeedCard = model.IsNeedCard;
                        gift.IsOpenDiscount = model.IsOpenDiscount;
                        gift.MallCardTypeList = model.MallCardTypeList;
                        // 等级优惠ID
                        if (model.DiscountPrices != null)
                        {
                            model.DiscountPrices.ForEach(e =>
                            {
                                if (string.IsNullOrEmpty(e.DiscountID))
                                {
                                    e.DiscountID = Mc.Util.GUDIHelper.GetBy32();
                                }
                            });
                        }
                        gift.DiscountPrices = model.DiscountPrices;
                        gift.Bonus = model.Bonus;
                        gift.PayMoney = model.PayMoney;
                        giftInfoOpLog.LimitStockType = new ChangeModel { OriginValue = gift.LimitStockType.Description(), CurrentValue = model.LimitStockType.Description() };
                        giftInfoOpLog.LimitCount = new ChangeModel { OriginValue = gift.LimitCount.ToString(), CurrentValue = model.LimitCount.ToString() };
                        gift.LimitStockType = model.LimitStockType;
                        gift.LimitCount = model.LimitCount;
                        if (gift.LimitStockType != LimitStockType.None)
                        {
                            var LimitStockCount = gift.LimitCount - (await GiftOrderBussiness.GetLimitStockCount(gift.ID, gift.LimitStockType));
                            LimitStockCount = LimitStockCount < 0 ? 0 : LimitStockCount;
                            giftInfoOpLog.LimitStockCount = new ChangeModel { OriginValue = gift.LimitStockCount.ToString(), CurrentValue = LimitStockCount.ToString() };
                            gift.LimitStockCount = LimitStockCount;
                            gift.UpdateLimitStockCountTime = DateTime.Now;
                        }
                        else
                        {
                            gift.LimitStockCount = gift.StockCount;
                            gift.UpdateLimitStockCountTime = DateTime.Now;
                        }
                    }
                    else
                    {
                        if (model.PayMoney != gift.PayMoney)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改金额!" });
                        }
                        if (model.Bonus != gift.Bonus)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改积分!" });
                        }
                        if (gift.IsNeedCard!= model.IsNeedCard) 
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员专享!" });
                        }
                        if (gift.DiscountPrices != null && model.DiscountPrices != null)
                        {
                            foreach (var item in model.DiscountPrices)
                            {
                                var itemPrices = gift.DiscountPrices.Where(x => x.DiscountID == item.DiscountID).FirstOrDefault();
                                if (itemPrices == null)
                                {
                                    return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                                }
                                else if (itemPrices.Bonus != item.Bonus)
                                {
                                    return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                                }
                                else if (itemPrices.Price != item.Price)
                                {
                                    return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                                }
                            }
                        }
                        else if (gift.DiscountPrices == null && model.DiscountPrices == null)
                        {
                        }
                        else
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                        }
                        if (model.IsDiscountUpdate == 1 && !string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.DiscountCoreConfigInfoID != gift.DiscountCoreConfigInfoID)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改兑换权益限制!" });
                        }
                        if (gift.LimitStockType != model.LimitStockType || gift.LimitCount != gift.LimitCount)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改库存限制!" });
                        }
                    }
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID)&&model.IsDiscountUpdate==1)
                    {
                        try
                        {
                            gift.DiscountCoreConfigInfoID = model.DiscountCoreConfigInfoID;
                            var setInfoRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                return Json(new { success = false, message = "保存失败,请重新设置兑换权益限制！" ,err= setInfoRes .Message});
                            }
                            else
                            {
                                gift.DiscountCoreId = setInfoRes.Data;
                            }
                        }
                        catch (Exception ex)
                        {
                            return Json(new { success = false, message = "保存失败,请重新设置兑换权益限制！", err = ex.Message });
                        }

                    }
                    await ChangeCardTypeName(gift.MallCardTypeList, gift.DiscountPrices, gift.MallID ?? 0);
                    await GiftInfoBusiness.Update(gift);
                    giftInfoOpLog.OperType = OperType.Update; 
                }
                else
                {
                    if (model.PayType == GiftPayType.MixedPayment && model.Bonus < 0)
                    {
                        return Json(new { success = false, message = "混合支付积分必须大于等于0!" });
                    }
                    var checkRes = CheckGiftInfo(model);
                    if (!checkRes.Item1) {
                        return Json(new { success = false, message = checkRes.Item2 });
                    }
                    var mall = MallBusiness.GetMall(model.MallID.Value);
                    model.MallName = mall.Name;
                    model.Content = content;
                    model.ExchangeDesc = desc;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = GiftStatus.Freezed;
                    model.IsOld = 1;
                    if (CopyGift == 1)
                    {
                       model.FirstOnlineTime = null;
                    }
                    if (!model.IsHaveThumbnail)
                    {
                        model.Thumbnail = "";
                    }
                    model.Photo = model.Photos.FirstOrDefault();
                    model.CouponCount = model.StockCount;// 投放券数量
                    // 等级优惠ID
                    if(model.DiscountPrices!=null)
                    {
                        model.DiscountPrices.ForEach(e =>
                        {
                            e.DiscountID = Mc.Util.GUDIHelper.GetBy32();
                        });
                    }

                    await GiftInfoBusiness.Add(model);
                    // 同步礼品
                    if (model.GiftType == Enum.GiftType.SyncGift)
                    {
                        string err = "";
                        model.ItemNo = "SWG" + model.ID.ToString();
                        model.Remark = $"{model.ItemNo}1";
                        if (SyncGiftBusiness.CreateGift(model.MallID.Value, model.ItemNo, model.Name, "卡券礼品", model.OnlineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), model.OfflineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), model.Content, model.Content, model.StockCount, model.StockCount, 0, model.MaxChangeCount, model.Bonus, out err))
                        {
                            await GiftInfoBusiness.Update(model);
                        }
                        else
                        {
                            model.Status = GiftStatus.Deleted;
                            await GiftInfoBusiness.Update(model);
                            return Json(new { success = false, message = "同步礼品异常," + err });
                        }
                    }
                    //如果有配置权益，需要设置规则信息
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID))
                    {
                        try
                        {
                            var setInfoRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                model.Status = GiftStatus.Deleted;
                                await GiftInfoBusiness.Update(model);
                                if (model.Status == GiftStatus.Deleted)
                                {
                                    return Json(new { success = false, message = "保存失败,请重新设置兑换权益限制！" });
                                }
                            }
                            else
                            {
                                model.DiscountCoreId = setInfoRes.Data;
                                await GiftInfoBusiness.Update(model);
                            }
                        }
                        catch (Exception ex)
                        {

                            model.Status = GiftStatus.Deleted;
                            await GiftInfoBusiness.Update(model);
                            if (model.Status == GiftStatus.Deleted)
                            {
                                return Json(new { success = false, message = ex.Message });
                            }
                        }

                    }
                    if (model.CRMGiftNoCoupon == 0)
                    {
                        var putInCoupons = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                        foreach (var coupon in model.VoucherCoupons)
                        {
                            putInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                            {
                                CardVoucherRuleID = long.Parse(coupon.ID),
                                EDMaxGet = coupon.LockCount,
                                EPMaxGet = coupon.LockCount,
                                IsEPMaxGetInfinite = true,
                                IsEDMaxGetInfinite = true,
                                PutInChannelID = 10,
                                StoreCount = coupon.LockCount,
                                ThirdPartyID = model.ID,                      
                                ThirdPartyItemID = coupon.ID+model.ItemNo,
                                ThirdPartyName = model.Name,
                                Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                            });
                        }

                        // 初始化投放券
                        var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = model.MallID.Value,
                            UserID = Identity.CMSUser.ID,
                            UserName = Identity.CMSUser.Name,
                        });

                        string error = "";
                        if (CardVoucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            foreach (var coupon in model.VoucherCoupons)
                            {
                                var voucher = CardVoucherRes.Data.ItemResult[model.ID.ToString() + coupon.ID + model.ItemNo];
                                coupon.CardVoucherRealID = voucher.PutInID.ToString();
                            }
                        }
                        else
                        {
                            model.Status = GiftStatus.Deleted;
                            error = CardVoucherRes.Message;
                            // 
                        }
                        await GiftInfoBusiness.Update(model);
                        if (model.Status == GiftStatus.Deleted)
                        {
                            //return Json(new { success = false, message = "创建的礼品失败,失败原因:" + error });
                            return Json(new { success = false, message = "保存失败,请重新设置兑换券！" });
                        }
                    }
                    giftInfoOpLog.OperType = OperType.Add;
                    giftInfoOpLog.GName = new ChangeModel { OriginValue = model.Name, CurrentValue = model.Name };
                    giftInfoOpLog.GID = model.ID;
                    giftInfoOpLog.GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[model.Status], CurrentValue = DataDict.GiftStatusDict[model.Status] };
                    giftInfoOpLog.GCategory = new ChangeModel { OriginValue = model.GiftCategoryName, CurrentValue = model.GiftCategoryName };
                    giftInfoOpLog.GItemNo = new ChangeModel { OriginValue = model.ItemNo, CurrentValue = model.ItemNo };
                    giftInfoOpLog.GStockCount = new ChangeModel { OriginValue = model.StockCount.ToString(), CurrentValue = model.StockCount.ToString() };
                    giftInfoOpLog.GOnLineTime = new ChangeModel { OriginValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), CurrentValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = model.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GLimitCount = new ChangeModel { OriginValue = model.MaxChangeCount.ToString(), CurrentValue = model.MaxChangeCount.ToString() };
                    giftInfoOpLog.GRank = new ChangeModel { OriginValue = model.OrderRank.ToString(), CurrentValue = model.OrderRank.ToString() };
                    giftInfoOpLog.GMarketPrice = new ChangeModel { OriginValue = model.MarketPrice?.ToString(), CurrentValue = model.MarketPrice?.ToString() };
                    giftInfoOpLog.GCardType = new ChangeModel { OriginValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "", CurrentValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "" };
                    giftInfoOpLog.GShowModel = new ChangeModel { OriginValue = model.IsNotShowInGiftList ? "隐藏" : "展示", CurrentValue = model.IsNotShowInGiftList ? "隐藏" : "展示" };
                    giftInfoOpLog.LimitStockType = new ChangeModel { OriginValue = model.LimitStockType.Description(), CurrentValue = model.LimitStockType.Description() };
                    giftInfoOpLog.LimitCount = new ChangeModel { OriginValue = model.LimitCount.ToString(), CurrentValue = model.LimitCount.ToString() };
                    giftInfoOpLog.LimitStockCount = new ChangeModel { OriginValue = model.LimitStockCount.ToString(), CurrentValue = model.LimitStockCount.ToString() };
                }
                giftInfoOpLog.OperatorTime = DateTime.Now;
                await GiftInfoOpLogBusiness.Add(giftInfoOpLog);

                return Json(new { success = true, ID = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.ToString() });
            }
        }

        /// <summary>
        /// 更改礼品状态
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> UpdateStatus(long MallID, long ID, GiftStatus? status)
        {
            if (!CheckMallPermission(MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }

            if (!status.HasValue)
            {
                return Json(new { success = false, message = "无效的状态" });
            }
            var old = await GiftInfoBusiness.GetGiftInfoDetail(ID, MallID);
            if (old==null) {
                return Json(new { success = false, message = "礼品不存在" });
            }
            if (old.Status== GiftStatus.Deleted)
            {
                return Json(new { success = false, message = "当前礼品已经删除，刷新列表重试" });
            }
            if (old.VoucherCoupons != null&& old.VoucherCoupons.Any(x=>string.IsNullOrEmpty(x.CardVoucherRealID)))
            {
                return Json(new { success = false, message = "礼品券投放失败,无法修改状态" });
            }
            // 删除退库存
            if (status.Value == GiftStatus.Deleted && (!string.IsNullOrEmpty(old.CardVoucherRealID) || old.VoucherCoupons!=null))
            {

                // 多券处理
                var pubInCoupons = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                if (old.VoucherCoupons == null)
                {
                    pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                    {
                        CardVoucherRuleID = old.CardVoucherRuleID,
                        IsEDMaxGetInfinite = true,
                        IsEPMaxGetInfinite = true,
                        ID =long.Parse(old.CardVoucherRealID),
                        StoreCount = -old.StockCount,
                        EDMaxGet = old.StockCount,
                        EPMaxGet = old.MaxChangeCount,
                        PutInChannelID=10,
                        ThirdPartyID = old.ID,
                        ThirdPartyItemID = old.ItemNo,
                        ThirdPartyName = old.Name,
                        Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                    });
                }
                else
                {
                    foreach (var coupon in old.VoucherCoupons)
                    {
                        pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                        {
                            CardVoucherRuleID = long.Parse(coupon.ID),
                            IsEDMaxGetInfinite = true,
                            IsEPMaxGetInfinite = true,
                            ID = long.Parse(coupon.CardVoucherRealID),
                            StoreCount = -coupon.Count* old.StockCount,
                            EDMaxGet = coupon.Count * old.StockCount,
                            EPMaxGet = old.MaxChangeCount,
                            PutInChannelID = 10,
                            ThirdPartyID = old.ID,
                            ThirdPartyItemID = coupon.ID + old.ItemNo,
                            ThirdPartyName = old.Name,
                            Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                        });
                    }
                }

                var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                {
                    UpdatePutInCoupon = pubInCoupons,
                    MallID = old.MallID.Value,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name,
                });
                if (voucherRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return Json(new { success = false, message = "删除失败,返还券库存,失败原因:" + voucherRes.Message });
                }
            }
            await GiftInfoBusiness.UpdateGiftStatus(ID, status.Value, old,new UpdatorModel() {
                ID= Identity.CMSUser.ID,
                Name= Identity.CMSUser.Name
            });
            var GiftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = MallID,
                OperatorID = Identity.CMSUser.ID,
                OperatorName = Identity.CMSUser.Name,
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = ID,
                GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[old.Status], CurrentValue = DataDict.GiftStatusDict[status.Value] }
            };
            await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);
            return Json(new { success = true });
        }

        /// <summary>
        /// 更改礼品状态
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> UpdateStatus_1(long MallID, long ID, GiftStatus? status)
        {
            if (!CheckMallPermission(MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }

            if (!status.HasValue)
            {
                return Json(new { success = false, message = "无效的状态" });
            }
            var old = await GiftInfoBusiness.GetGiftInfoDetail(ID,MallID);
            if (old==null) {
                return Json(new { success = false, message = "当前礼品不存在" });
            }
            if (old.Status == GiftStatus.Deleted && status != GiftStatus.Deleted)
            {
                return Json(new { success = false, message = "当前礼品已经删除，刷新列表重试" });
            }
            // 删除退库存
            if (status.Value == GiftStatus.Deleted && (!string.IsNullOrEmpty(old.CardVoucherRealID) || old.VoucherCoupons != null))
            {

                // 多券处理
                var pubInCoupons = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                if (old.VoucherCoupons == null)
                {
                    pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                    {
                        CardVoucherRuleID = old.CardVoucherRuleID,
                        IsEDMaxGetInfinite = true,
                        IsEPMaxGetInfinite = true,
                        ID = long.Parse(old.CardVoucherRealID),
                        StoreCount = -old.StockCount,
                        EDMaxGet = old.StockCount,
                        EPMaxGet = old.MaxChangeCount,
                        PutInChannelID = 10,
                        ThirdPartyID = old.ID,
                        ThirdPartyItemID = old.ItemNo,
                        ThirdPartyName = old.Name,
                        Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                    });
                }
                else
                {
                    foreach (var coupon in old.VoucherCoupons)
                    {
                        pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                        {
                            CardVoucherRuleID = long.Parse(coupon.ID),
                            IsEDMaxGetInfinite = true,
                            IsEPMaxGetInfinite = true,
                            ID = long.Parse(coupon.CardVoucherRealID),
                            StoreCount = -coupon.Count * old.StockCount,
                            EDMaxGet = coupon.Count * old.StockCount,
                            EPMaxGet = old.MaxChangeCount,
                            PutInChannelID = 10,
                            ThirdPartyID = old.ID,
                            ThirdPartyItemID = coupon.ID + old.ItemNo,
                            ThirdPartyName = old.Name,
                            Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                        });
                    }
                }

                var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                {
                    UpdatePutInCoupon = pubInCoupons,
                    MallID = old.MallID.Value,
                    UserID = Identity.CMSUser.ID,
                    UserName = Identity.CMSUser.Name,
                });
                if (voucherRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return Json(new { success = false, message = "删除失败,返还券库存,失败原因:" + voucherRes.Message });
                }
            }
            await GiftInfoBusiness.UpdateGiftStatus(ID, status.Value, old, new UpdatorModel()
            {
                ID = Identity.CMSUser.ID,
                Name = Identity.CMSUser.Name
            });
            var GiftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = MallID,
                OperatorID = Identity.CMSUser.ID,
                OperatorName = Identity.CMSUser.Name,
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = ID,
                GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[old.Status], CurrentValue = DataDict.GiftStatusDict[status.Value] }
            };
            await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);
            return Json(new { success = true });
        }
        /// <summary>
        /// 更改礼品权重或库存
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> UpdateGiftStock(long MallID, long ID, int operateType, int count)
        {
            if (!CheckMallPermission(MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(ID, MallID);
            if (gift==null) {
                return Json(new { success = false, message = "礼品不存在" });
            }
            if (-count > gift.StockCount)
            {
                return Json(new { success = false, message = "调整的券数量不能大于现存的库存!" });
            }

            var GiftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = MallID,
                OperatorID = Identity.CMSUser.ID,
                OperatorName = Identity.CMSUser.Name,
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = ID
            };
            // 1、权重OrderRank 2、库存 StockCount 3、礼品兑换数量上限/人MaxChangeCount  4、礼品兑换数量上限/次SingleExchangeCount 5、礼品兑换数量上限/日OneDayMaxChangeCount  CurrentCountDiv
            switch (operateType)
            {
                case 1:
                    await GiftInfoBusiness.UpdateGiftStockCount(ID, orderRank: count, updator:new UpdatorModel()
                    {
                        ID = Identity.CMSUser.ID,
                        Name = Identity.CMSUser.Name
                    });
                    GiftInfoOpLog.GRank = new ChangeModel { OriginValue = gift.OrderRank.ToString(), CurrentValue = count.ToString() };
                    break;
                case 2:
                    break;
                case 3:
                    await GiftInfoBusiness.UpdateGiftStockCount(ID, maxChangeCount: count,updator:new UpdatorModel()
                    {
                        ID = Identity.CMSUser.ID,
                        Name = Identity.CMSUser.Name
                    });
                    break;
            }
            if ((gift.CRMGiftNoCoupon == 1 || gift.ExpressType == ExpressType.Express) && operateType == 2)
            {
                // 操作日志
                gift = await GiftInfoBusiness.UpdateGiftStockCount(ID, stockCount: count, updator: new UpdatorModel()
                {
                    ID = Identity.CMSUser.ID,
                    Name = Identity.CMSUser.Name
                });
                GiftInfoOpLog.GStockCount = new ChangeModel { OriginValue = gift.StockCount.ToString(), CurrentValue = count.ToString() };
                await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);
                return Json(new { success = true });
            }
            if (operateType == 2)
            {
                try
                {

                    // 多券处理
                    var pubInCoupons = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> ();
                    if(gift.VoucherCoupons == null)
                    {
                        pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                        {
                            CardVoucherRuleID = gift.CardVoucherRuleID,
                            IsEDMaxGetInfinite = true,
                            IsEPMaxGetInfinite = true,
                            ID = long.Parse(gift.CardVoucherRealID),
                            StoreCount = count,
                            EDMaxGet = gift.StockCount + count,
                            EPMaxGet = gift.MaxChangeCount,
                            PutInChannelID = 10,
                            ThirdPartyID = gift.ID,

                            ThirdPartyItemID = gift.ItemNo,
                            ThirdPartyName = gift.Name,
                            Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                        });
                    }
                    else
                    {
                        foreach(var coupon in gift.VoucherCoupons)
                        {
                            
                            pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                            {
                                CardVoucherRuleID = long.Parse(coupon.ID),
                                IsEDMaxGetInfinite = true,
                                IsEPMaxGetInfinite = true,
                                ID = long.Parse(coupon.CardVoucherRealID),
                                StoreCount = (count * coupon.Count),
                                EDMaxGet = gift.StockCount + (count * coupon.Count),
                                EPMaxGet = gift.MaxChangeCount,
                                PutInChannelID = 10,
                                ThirdPartyID = gift.ID,
                                ThirdPartyItemID = coupon.ID + gift.ItemNo,
                                ThirdPartyName = gift.Name,
                                Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                            });
                            coupon.LockCount += count * coupon.Count;
                        }
                    }

                    var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                    {
                        UpdatePutInCoupon = pubInCoupons,
                        MallID = gift.MallID.Value,
                        UserID = Identity.CMSUser.ID,
                        UserName = Identity.CMSUser.Name,
                    });
                    if (voucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        gift = await GiftInfoBusiness.UpdateGiftStockCount(ID, stockCount: count, coupons:gift.VoucherCoupons, updator: new UpdatorModel()
                        {
                            ID = Identity.CMSUser.ID,
                            Name = Identity.CMSUser.Name
                        });
                        GiftInfoOpLog.GStockCount = new ChangeModel { OriginValue = gift.StockCount.ToString(), CurrentValue = count.ToString() };
                        // 操作日志
                        await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);
                        // 库存提醒
                        if (gift.StockCount > 0)
                        {
                            var notRes = await DoGiftStockNotice(gift);
                            if (!notRes.Item1)
                            {
                                return Json(new { success = false, message = "投放库存修改成功,提存提醒失败，失败原因" + notRes.Item2 });
                            }
                        }

                        return Json(new { success = true });
                    }
                    return Json(new { success = false, message = "投放库存修改失败," + voucherRes.Message });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "投放库存修改失败," + ex.ToString() });
                }
            }
            // 操作日志
            await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);
            return Json(new { success = true });
        }

        /// <summary>
        /// 库存提醒
        /// </summary>
        /// <param name="gift"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DoGiftStockNotice(GiftInfo gift)
        {
            // 配置
            var giftConfig = await MallGiftConfigBusiness.GetMallGiftConfig(gift.MallID.Value);
            if (giftConfig?.IsArrivalNotice ?? false)
            {
                // 查询待通知人员
                var noticeList = await GiftStockNoticeBusiness.GetNoticeList(gift.MallID.Value, gift.ID);
                if (noticeList.Count > 0)
                {
                    // 批量异步循环推送
                    foreach (var notice in noticeList)
                    {
                        try
                        {
                            Mc.MessageCenter.Client.TemplateMessageService.Instance.SendAsync(new MessageCenter.Protocol.TemplateMessage
                            {
                                MallId = (int)gift.MallID,
                                BusinessNodeId = "Notice",
                                BusinessModuleId = "Gift_Bonus",
                                Parameters = new Dictionary<string, string> {
                                        { "GiftName", gift.Name },
                                        { "MallName", gift.MallName },
                                        { "GiftID", gift.ID.ToString() },
                                        { "MallID",gift.MallID.ToString() },
                                        { "Time",notice.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") },
                                        { "Bonus",gift.Bonus.ToString("F0")+"积分" }
                                    },
                                Mobile = notice.Mobile,
                                UserId = notice.UID,
                            });
                            //if (!string.IsNullOrEmpty(notice.AuthApplyId))
                            //{
                            _ = Task.Run(async () =>
                                            await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                                            {
                                                MallId = gift.MallID.Value,
                                                Module = "gift_bonus",
                                                Event = "arrival_notice",
                                                UserAuth = new MessageCenter2.Client.contract.UserAuth()
                                                {
                                                    UserId = notice.UID
                                                },
                                                Order = new MessageCenter2.Client.contract.OrderCollection()
                                                {
                                                    BusinessId = notice.ID + "_"+gift.MallID,
                                                    AuthApplyId = notice.AuthApplyId,
                                                    RelationId = notice.ID.ToString()
                                                },
                                                Parameters = new Dictionary<string, string> {
                                                                                    { "giftName", gift.Name },
                                                                                    { "mallName", gift.MallName },
                                                                                    { "giftId", gift.ID.ToString() },
                                                                                    { "mallid",gift.MallID.ToString() },
                                                                                    { "time",notice.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") },
                                                                                    { "bonus",gift.Bonus.ToString("F0")+"积分" }
                                                },
                                            })
                                  );
                            //}
                        }
                        catch (Exception)
                        {

                            throw;
                        }
                    }
                    await GiftStockNoticeBusiness.UpdateNoticeStatusByIds(noticeList.Select(e => e.ID).ToList());
                }
            }
            return new Tuple<bool, string>(true, "");
        }

        public async Task<JsonResult> UpdateGiftBonus(long ID, double bonus)
        {
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(ID);
            if (!CheckMallPermission(gift.MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            if (gift == null || gift.Status != GiftStatus.Freezed || gift.GiftType != GiftType.MallCooGift)
            {
                return Json(new { success = false, message = "礼品不存在或不可修改积分!" });
            }
            if (gift.GiftType == GiftType.SyncGift)
            {
                return Json(new { success = false, message = "暂不支持!" });
            }
            if (bonus < 0)
            {
                return Json(new { success = false, message = "积分必须大于等于0!" });
            }

            #region 混合支付积分可以等于0  2019年11月7日
            //if (gift.PayType == GiftPayType.MixedPayment && bonus == 0)
            //{
            //    return Json(new { success = false, message = "混合支付积分必须大于0!" });
            //} 
            if (gift.IsOpenDiscount&&gift.DiscountPrices!=null&&gift.DiscountPrices.Count>0)
            {
                foreach (var item in gift.DiscountPrices)
                {
                    if (item.Bonus> bonus) {

                        return Json(new { success = false, message = "默认积分不能低于优惠价积分" });
                    }
                }

            }
            #endregion
            var GiftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = gift.MallID.Value,
                OperatorID = Identity.CMSUser.ID,
                OperatorName = Identity.CMSUser.Name,
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = ID,
                GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString("F0"), CurrentValue = bonus.ToString("F0") }
            };
            await GiftInfoBusiness.UpdateGiftBonus(ID, bonus, updator: new UpdatorModel()
            {
                ID = Identity.CMSUser.ID,
                Name = Identity.CMSUser.Name
            });
            // 操作日志
            await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);

            return Json(new { success = true });
        }
        #endregion

        #region 修改金额
        public async Task<JsonResult> UpdateGiftMoney(long ID, double money)
        {
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(ID);
            if (!CheckMallPermission(gift.MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            if (gift == null || gift.Status != GiftStatus.Freezed || gift.GiftType != GiftType.MallCooGift)
            {
                return Json(new { success = false, message = "礼品不存在或不可修改金额!" });
            }
            if (gift.IsOpenDiscount && gift.DiscountPrices != null && gift.DiscountPrices.Count > 0)
            {
                foreach (var item in gift.DiscountPrices)
                {
                    if (item.Price > money)
                    {
                        return Json(new { success = false, message = "默认支付金额不能低于优惠价金额" });
                    }
                }

            }
            var GiftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = gift.MallID.Value,
                OperatorID = Identity.CMSUser.ID,
                OperatorName = Identity.CMSUser.Name,
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = ID,
                GPrice = new ChangeModel { OriginValue = gift.PayMoney.ToString("F2"), CurrentValue = money.ToString("F2") }
            };
            await GiftInfoBusiness.UpdateGiftPayMoney(ID, money, updator: new UpdatorModel()
            {
                ID = Identity.CMSUser.ID,
                Name = Identity.CMSUser.Name
            });
            // 操作日志
            await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);

            return Json(new { success = true });
        }
        #endregion


        #region 口碑券模块
        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.KouBeiGiftList)]
        public async Task<ActionResult> KouBeiList(long mallID)
        {
            var giftConfig = await MallGiftConfigBusiness.GetMallGiftConfig(mallID);
            ViewBag.mallID = mallID;
            // 支付方式
            ViewBag.PayType = giftConfig?.PayType ?? GiftPayType.BonusPayment;
            return View();
        }

        /// <summary>
        /// 礼品查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PartialViewResult> KouBeiListView(long mallID, string keyword, DateTime? StartTime, DateTime? EndTime, string jsFunc, GiftStatus? status, GiftPayType? payType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                if (EndTime.HasValue)
                {
                    EndTime = EndTime.Value.AddDays(1);
                }
                var list = GiftInfoBusiness.GetGiftInfoList(mallID, StartTime, EndTime, keyword, status, payType, sortBy, sortDirection, pageIndex, pageSize, CouponType.KouBeiCoupon);
                var count = GiftInfoBusiness.GetGiftInfoListCount(mallID, StartTime, EndTime, keyword, status, payType, CouponType.KouBeiCoupon);
                await Task.WhenAll(list, count);

                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
                ViewBag.MallID = mallID;
                ViewBag.SortBy = sortBy;
                ViewBag.sortDirection = sortDirection;
                return PartialView(list.Result);
            }
            catch (Exception ex)
            {
                return PartialView(null);
            }
        }

        public async Task<ActionResult> KouBeiEdit(long mallID, long? ID, int payType = 0)
        {
            ViewBag.mallID = mallID;
            ViewBag.SelectPayType = payType;
            ViewBag.GiftCategoryList = await GiftCategoryBusiness.GetGiftCategoryListByMallID(mallID);
            //ViewBag.MemberCardConfigList = MemberCardConfigBusiness.GetMemberCardConfigList(mallID);
            var memberCardConfigList = new List<MemberCardConfig>();
            var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallID
            });
            if (cardConfigRes.Code == 1)
            {
                memberCardConfigList = cardConfigRes.Data.Select(e => new MemberCardConfig
                {
                    ID = e.ID,
                    MallID = mallID,
                    Title = e.Title
                }).ToList();
            }
            ViewBag.MemberCardConfigList = memberCardConfigList;
            if (ID.HasValue)
            {
                var opLogList = await GiftInfoOpLogBusiness.GetGiftInfoOpLogList(mallID, ID.Value);
                ViewBag.OpLogList = opLogList;
                var gift = await GiftInfoBusiness.GetGiftInfoDetail(ID.Value);
                return View(gift);
            }

            var giftN = new GiftInfo();
            var giftConfig = await MallGiftConfigBusiness.GetMallGiftConfig(mallID);
            giftN.ExchangeDesc = giftConfig == null ? "" : giftConfig.ExchangeNotes;
            // 支付方式
            ViewBag.PayType = giftConfig?.PayType ?? Enum.GiftPayType.BonusPayment;
            giftN.MallID = mallID;
            return View(giftN);
        }

        /// <summary>
        /// 礼品保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> SaveKoubeiGift(string postData, string content, string desc)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                GiftInfo model = null;
                try
                {
                    model = JsonConvert.DeserializeObject<GiftInfo>(postData);
                }
                catch (Exception)
                {
                    return Json(new { success = false, message = "参数异常" });
                }
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }

                var giftInfoOpLog = new GiftInfoOpLog() { MallID = model.MallID.Value, OperatorID = Identity.CMSUser.ID, OperatorName = Identity.CMSUser.Name };

                if (model.ID > 0)
                {
                    var gift = await GiftInfoBusiness.GetGiftInfoDetail(model.ID);
                    if (gift == null)
                    {
                        return Json(new { success = false, message = "参数错误，不存在该数据" });
                    }
                    giftInfoOpLog.GName = new ChangeModel { OriginValue = gift.Name, CurrentValue = model.Name };
                    giftInfoOpLog.GID = gift.ID;
                    giftInfoOpLog.GCategory = new ChangeModel { OriginValue = gift.GiftCategoryName, CurrentValue = model.GiftCategoryName };
                    giftInfoOpLog.GItemNo = new ChangeModel { OriginValue = gift.ItemNo, CurrentValue = model.ItemNo };
                    giftInfoOpLog.GOnLineTime = new ChangeModel { OriginValue = gift.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + gift.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), CurrentValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GLimitCount = new ChangeModel { OriginValue = gift.MaxChangeCount.ToString(), CurrentValue = model.MaxChangeCount.ToString() };
                    giftInfoOpLog.GRank = new ChangeModel { OriginValue = gift.OrderRank.ToString(), CurrentValue = model.OrderRank.ToString() };
                    giftInfoOpLog.GCardType = new ChangeModel { OriginValue = gift.MallCardTypeList != null ? string.Join(",", gift.MallCardTypeList.Select(e => e.Name)) : "", CurrentValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "" };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GMarketPrice = new ChangeModel { OriginValue = gift.MarketPrice?.ToString(), CurrentValue = model.MarketPrice?.ToString() };
                    giftInfoOpLog.GShowModel = new ChangeModel { OriginValue = gift.IsNotShowInGiftList ? "隐藏" : "展示", CurrentValue = model.IsNotShowInGiftList ? "隐藏" : "展示" };
                    giftInfoOpLog.GPrice = new ChangeModel { OriginValue = gift.PayMoney.ToString(), CurrentValue = model.PayMoney.ToString() };


                    // 礼品名称
                    gift.Name = model.Name;
                    // 三方礼品库存
                    if (gift.GiftType == GiftType.CRMGift)
                    {
                        gift.ThirdStockCount = SyncGiftBusiness.GetGiftStock(gift.MallID.Value, gift.ItemNo);
                    }
                    // 礼品图片
                    gift.Photo = model.Photo;
                    // 礼品说明
                    gift.Content = content;
                    gift.IsHaveThumbnail = model.IsHaveThumbnail;
                    gift.Thumbnail = model.Thumbnail;
                    gift.OrderRank = model.OrderRank;
                    gift.MaxChangeCount = model.MaxChangeCount;
                    gift.UpdatorID = Identity.CMSUser.ID;
                    gift.Updator = Identity.CMSUser.Name;
                    gift.UpdateTime = DateTime.Now;
                    /// 礼品分类id
                    gift.GiftCategoryID = model.GiftCategoryID;
                    gift.GiftCategoryName = model.GiftCategoryName;

                    gift.IsNeedCard = model.IsNeedCard;
                    ///参与商场会员卡类型
                    gift.MallCardTypeList = model.MallCardTypeList;
                    // 上架时间
                    gift.OnlineTime = model.OnlineTime;
                    // 下架时间
                    gift.OfflineTime = model.OfflineTime;
                    gift.ExchangeStartTime = model.ExchangeStartTime;
                    gift.ExchangeEndTime = model.ExchangeEndTime;
                    gift.IsMPGift = model.IsMPGift;
                    gift.MPPrice = model.IsMPGift ? model.MPPrice : 0;
                    gift.ExchangeDesc = desc;


                    gift.MarketPrice = model.MarketPrice;
                    gift.Remark = model.Remark;

                    gift.ItemNo = model.ItemNo;
                    if (gift.CardVoucherRuleID != model.CardVoucherRuleID)
                    {
                        gift.CardVoucherRuleID = model.CardVoucherRuleID;
                    }

                    gift.IsNotShowInGiftList = model.IsNotShowInGiftList;

                    gift.PayType = model.PayType;
                    gift.PayMoney = model.PayMoney;

                    await GiftInfoBusiness.Update(gift);

                    giftInfoOpLog.OperType = OperType.Update;

                }
                else
                {
                    if (model.PayType == GiftPayType.MixedPayment && model.Bonus == 0)
                    {
                        return Json(new { success = false, message = "混合支付积分必须大于0!" });
                    }
                    var mall = MallBusiness.GetMall(model.MallID.Value);
                    model.MallName = mall.Name;
                    model.Content = content;
                    model.ExchangeDesc = desc;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = GiftStatus.Normal;
                    model.CouponCount = model.StockCount;// 投放券数量
                    await GiftInfoBusiness.Add(model);

                    // 初始化投放券
                    var CardVoucherRes = await Mallcoo.KoubeiTicket.Service.Client.APIClient.GetInstance.PutAsync(new Mallcoo.KoubeiTicket.Service.Client.ContractModel.DTO.PutRequest
                    {
                        MallID = model.MallID.Value,
                        PutInsert = new Mallcoo.KoubeiTicket.Service.Client.ContractModel.DTO.PutInsertModel
                        {
                            ActivityID = model.CardVoucherRuleID,
                            McPutChannel = Mallcoo.KoubeiTicket.Service.Client.Enum.MarketingActivity.McPutChannel.CashGift,
                            RelationID = model.ID.ToString(),
                            RelationName = model.Name
                        },
                        UserID = Identity.CMSUser.ID,
                        UserName = Identity.CMSUser.Name
                    });

                    string error = "";
                    if (CardVoucherRes.Code == 1 && CardVoucherRes.Data.PutInsertResponse.Code == 1)
                    {
                        if (CardVoucherRes.Data.PutInsertResponse.Code != 1)
                        {
                            model.Status = GiftStatus.Deleted;
                            error = CardVoucherRes.Data.PutInsertResponse.Message;
                        }
                        else
                        {
                            model.CardVoucherRealID = CardVoucherRes.Data.PutInsertResponse.Data.ToString();
                        }
                    }
                    else
                    {
                        model.Status = GiftStatus.Deleted;
                        error = CardVoucherRes.Message;
                        // 
                    }
                    await GiftInfoBusiness.Update(model);
                    if (model.Status == GiftStatus.Deleted)
                    {
                        //return Json(new { success = false, message = "创建的礼品失败,失败原因:" + error });
                        return Json(new { success = false, message = "保存失败,请重新设置兑换券！" });
                    }

                    giftInfoOpLog.OperType = OperType.Add;
                    giftInfoOpLog.GName = new ChangeModel { OriginValue = model.Name, CurrentValue = model.Name };
                    giftInfoOpLog.GID = model.ID;
                    giftInfoOpLog.GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[model.Status], CurrentValue = DataDict.GiftStatusDict[model.Status] };
                    giftInfoOpLog.GCategory = new ChangeModel { OriginValue = model.GiftCategoryName, CurrentValue = model.GiftCategoryName };
                    giftInfoOpLog.GItemNo = new ChangeModel { OriginValue = model.ItemNo, CurrentValue = model.ItemNo };
                    giftInfoOpLog.GStockCount = new ChangeModel { OriginValue = model.StockCount.ToString(), CurrentValue = model.StockCount.ToString() };
                    giftInfoOpLog.GOnLineTime = new ChangeModel { OriginValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), CurrentValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = model.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GLimitCount = new ChangeModel { OriginValue = model.MaxChangeCount.ToString(), CurrentValue = model.MaxChangeCount.ToString() };
                    giftInfoOpLog.GRank = new ChangeModel { OriginValue = model.OrderRank.ToString(), CurrentValue = model.OrderRank.ToString() };
                    giftInfoOpLog.GMarketPrice = new ChangeModel { OriginValue = model.MarketPrice?.ToString(), CurrentValue = model.MarketPrice?.ToString() };
                    giftInfoOpLog.GCardType = new ChangeModel { OriginValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "", CurrentValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "" };
                    giftInfoOpLog.GShowModel = new ChangeModel { OriginValue = model.IsNotShowInGiftList ? "隐藏" : "展示", CurrentValue = model.IsNotShowInGiftList ? "隐藏" : "展示" };
                }
                giftInfoOpLog.OperatorTime = DateTime.Now;
                await GiftInfoOpLogBusiness.Add(giftInfoOpLog);

                return Json(new { success = true, ID = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        #endregion

        #region 物流方式
        /// <summary>
        /// 礼品保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> SaveGift_E(string postData, string content, string desc,int CopyGift = 0)
        {
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                // var HasPMS_GiftDiscountPrice = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.GiftDiscountPrice);
                GiftInfo model = null;
                try
                {
                    model = JsonConvert.DeserializeObject<GiftInfo>(postData);
                }
                catch (Exception)
                {
                    return Json(new { success = false, message = "参数异常" });
                }
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }

                var checkImageRes = checkImage(model);
                if (!checkImageRes.Item1)
                {
                    return Json(new { success = false, message = checkImageRes.Item2 });
                }

                var giftInfoOpLog = new GiftInfoOpLog() { MallID = model.MallID.Value, OperatorID = Identity.CMSUser.ID, OperatorName = Identity.CMSUser.Name };
                if (!model.IsShowTakePlace)
                {
                    model.TakePlace = "";
                }
                if (model.ID > 0)
                {
                    var gift = await GiftInfoBusiness.GetGiftInfoDetail(model.ID,model.MallID.Value);
                    if (gift == null)
                    {
                        return Json(new { success = false, message = "参数错误，不存在该数据" });
                    }
                    giftInfoOpLog.GName = new ChangeModel { OriginValue = gift.Name, CurrentValue = model.Name };
                    giftInfoOpLog.GID = gift.ID;
                    giftInfoOpLog.GCategory = new ChangeModel { OriginValue = gift.GiftCategoryName, CurrentValue = model.GiftCategoryName };
                    giftInfoOpLog.GItemNo = new ChangeModel { OriginValue = gift.ItemNo, CurrentValue = model.ItemNo };
                    giftInfoOpLog.GOnLineTime = new ChangeModel { OriginValue = gift.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + gift.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), CurrentValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GLimitCount = new ChangeModel { OriginValue = gift.MaxChangeCount.ToString(), CurrentValue = model.MaxChangeCount.ToString() };
                    giftInfoOpLog.GRank = new ChangeModel { OriginValue = gift.OrderRank.ToString(), CurrentValue = model.OrderRank.ToString() };
                    giftInfoOpLog.GCardType = new ChangeModel { OriginValue = gift.MallCardTypeList != null ? string.Join(",", gift.MallCardTypeList.Select(e => e.Name)) : "", CurrentValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "" };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GMarketPrice = new ChangeModel { OriginValue = gift.MarketPrice?.ToString(), CurrentValue = model.MarketPrice?.ToString() };
                    giftInfoOpLog.GShowModel = new ChangeModel { OriginValue = gift.IsNotShowInGiftList ? "隐藏" : "展示", CurrentValue = model.IsNotShowInGiftList ? "隐藏" : "展示" };
                    giftInfoOpLog.GPrice = new ChangeModel { OriginValue = gift.PayMoney.ToString(), CurrentValue = model.PayMoney.ToString() };
                    var config = await MallGiftConfigBusiness.GetMallGiftConfig(gift.MallID.Value);
                    if (config != null && config.IsCaptcha)
                    {
                        gift.IsCaptcha = model.IsCaptcha;
                    }
                    // 礼品名称
                    gift.Name = model.Name;
                    // 礼品图片
                    // gift.Photo = model.Photo;
                    gift.Photo = model.Photos.FirstOrDefault();
                    gift.Photos = model.Photos;
                    // 礼品说明
                    gift.Content = content;
                    gift.IsHaveThumbnail = model.IsHaveThumbnail;
                    gift.Thumbnail = model.Thumbnail;
                    gift.OrderRank = model.OrderRank;
                    gift.MaxChangeCount = model.MaxChangeCount;
                    gift.UpdatorID = Identity.CMSUser.ID;
                    gift.Updator = Identity.CMSUser.Name;
                    gift.UpdateTime = DateTime.Now;
                    /// 礼品分类id
                    gift.GiftCategoryID = model.GiftCategoryID;
                    gift.GiftCategoryName = model.GiftCategoryName;

                    //gift.IsNeedCard = model.IsNeedCard;
                    ///参与商场会员卡类型
                    //gift.MallCardTypeList = model.MallCardTypeList;
                    // 上架时间
                    gift.OnlineTime = model.OnlineTime;
                    // 下架时间
                    gift.OfflineTime = model.OfflineTime;
                    gift.ExchangeStartTime = model.ExchangeStartTime;
                    gift.ExchangeEndTime = model.ExchangeEndTime;
                    gift.IsMPGift = model.IsMPGift;
                    gift.MPPrice = model.IsMPGift ? model.MPPrice : 0;
                    gift.ExchangeDesc = desc;

                    gift.ExpressType = ExpressType.Express;

                    gift.MarketPrice = model.MarketPrice;
                    gift.Remark = model.Remark;

                    gift.ItemNo = model.ItemNo;

                    gift.IsNotShowInGiftList = model.IsNotShowInGiftList;
                    gift.IsNotShowSellStock = model.IsNotShowSellStock;
                    gift.IsNeedVIPCard = model.IsNeedVIPCard;
                    //gift.PayType = model.PayType;
                    //gift.PayMoney = model.PayMoney;

                    gift.IsNewPeopleGift = model.IsNewPeopleGift;
                    gift.NewPeopleGiftRule = model.NewPeopleGiftRule;


                    gift.IsWheelPlanting = model.IsWheelPlanting;
                    gift.WheelPlantingRate = model.WheelPlantingRate;
                    gift.ShareContent = model.ShareContent;
                    gift.IsShare = model.IsShare;
                    gift.IsRefund = model.IsRefund;
                    gift.RefundInfo = model.RefundInfo;
                    gift.Labels = model.Labels;
                    if (gift.Status == GiftStatus.Freezed)//等于冻结中都可以修改
                    {
                        gift.IsNeedCard = model.IsNeedCard;
                        gift.MallCardTypeList = model.MallCardTypeList;
                        gift.IsOpenDiscount = model.IsOpenDiscount;
                        // 等级优惠ID
                        if (model.DiscountPrices != null)
                        {
                            model.DiscountPrices.ForEach(e =>
                            {
                                if (string.IsNullOrEmpty(e.DiscountID))
                                {
                                    e.DiscountID = Mc.Util.GUDIHelper.GetBy32();
                                }
                            });
                        }
                        gift.DiscountPrices = model.DiscountPrices;
                        gift.Bonus = model.Bonus;
                        gift.PayMoney = model.PayMoney;
                        giftInfoOpLog.LimitStockType = new ChangeModel { OriginValue = gift.LimitStockType.Description(), CurrentValue = model.LimitStockType.Description() };
                        giftInfoOpLog.LimitCount = new ChangeModel { OriginValue = gift.LimitCount.ToString(), CurrentValue = model.LimitCount.ToString() };
                        gift.LimitStockType = model.LimitStockType;
                        gift.LimitCount = model.LimitCount;
                        if (gift.LimitStockType != LimitStockType.None)
                        {
                            var LimitStockCount= gift.LimitCount - (await GiftOrderBussiness.GetLimitStockCount(gift.ID, gift.LimitStockType));
                            LimitStockCount = LimitStockCount < 0 ? 0 : LimitStockCount;
                            giftInfoOpLog.LimitStockCount = new ChangeModel { OriginValue = gift.LimitStockCount.ToString(), CurrentValue = LimitStockCount.ToString() };
                            gift.LimitStockCount = LimitStockCount;
                            gift.UpdateLimitStockCountTime = DateTime.Now;
                        }
                        else 
                        {
                            gift.LimitStockCount = gift.StockCount;
                            gift.UpdateLimitStockCountTime = DateTime.Now;
                        }
                    }
                    else
                    {
                        if (model.PayMoney != gift.PayMoney)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改金额!" });
                        }
                        if (model.Bonus != gift.Bonus)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改积分!" });
                        }
                        if (gift.DiscountPrices != null && model.DiscountPrices != null)
                        {
                            foreach (var item in model.DiscountPrices)
                            {
                                var itemPrices = gift.DiscountPrices.Where(x => x.DiscountID == item.DiscountID).FirstOrDefault();
                                if (itemPrices == null)
                                {
                                    return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                                }
                                else if (itemPrices.Bonus != item.Bonus)
                                {
                                    return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                                }
                                else if (itemPrices.Price != item.Price)
                                {
                                    return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                                }
                            }
                        }
                        else if (gift.DiscountPrices == null && model.DiscountPrices == null)
                        {
                        }
                        else
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改会员优惠价!" });
                        }
                        if (model.IsDiscountUpdate == 1 && !string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.DiscountCoreConfigInfoID != gift.DiscountCoreConfigInfoID)
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改兑换权益限制!" });
                        }
                        if (gift.LimitStockType!=model.LimitStockType||gift.LimitCount != gift.LimitCount) 
                        {
                            return Json(new { success = false, message = "该礼品状态不是冻结中，不能更改库存限制!" });
                        }
                    }
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.IsDiscountUpdate == 1)
                    {
                        try
                        {
                            gift.DiscountCoreConfigInfoID = model.DiscountCoreConfigInfoID;
                            var setInfoRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                return Json(new { success = false, message = "保存失败,请重新设置兑换权益限制！", err = setInfoRes.Message });
                            }
                            else
                            {
                                gift.DiscountCoreId = setInfoRes.Data;
                            }
                        }
                        catch (Exception ex)
                        {
                            return Json(new { success = false, message = "保存失败,请重新设置兑换权益限制！", err = ex.Message });
                        }

                    }
                    await ChangeCardTypeName(gift.MallCardTypeList, gift.DiscountPrices,gift.MallID??0);
                    await GiftInfoBusiness.Update(gift);

                    giftInfoOpLog.OperType = OperType.Update;

                }
                else
                {
                    //if (model.PayType == GiftPayType.MixedPayment && model.Bonus == 0)
                    //{
                    //    return Json(new { success = false, message = "混合支付积分必须大于0!" });
                    //}
                    var checkRes = CheckGiftInfo(model);
                    if (!checkRes.Item1)
                    {
                        return Json(new { success = false, message = checkRes.Item2 });
                    }
                    var mall = MallBusiness.GetMall(model.MallID.Value);
                    model.MallName = mall.Name;
                    model.Content = content;
                    model.ExchangeDesc = desc;
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    model.Status = GiftStatus.Freezed;
                    model.IsOld = 1;
                    if (CopyGift == 1)
                    {
                        model.FirstOnlineTime = null;
                    }

                    if (model.DiscountPrices != null)
                    {
                        model.DiscountPrices.ForEach(e =>
                        {
                            e.DiscountID = Mc.Util.GUDIHelper.GetBy32();
                        });
                    }

                    model.Photo = model.Photos.FirstOrDefault();
                    model.ExpressType = ExpressType.Express;
                    model.CouponCount = model.StockCount;// 投放券数量
                    await GiftInfoBusiness.Add(model);
                    //如果有配置权益，需要设置规则信息
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID)) 
                    {
                        try
                        {
                            var setInfoRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountSetInfo(new Park.DiscountService.ContractModel.DiscountCore.BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1)
                            { //失败
                                model.Status = GiftStatus.Deleted;
                                await GiftInfoBusiness.Update(model);
                                if (model.Status == GiftStatus.Deleted)
                                {
                                    return Json(new { success = false, message = "保存失败,请重新设置兑换权益限制！" });
                                }
                            }
                            else
                            {
                                model.DiscountCoreId = setInfoRes.Data;
                                await GiftInfoBusiness.Update(model);
                            }
                        }
                        catch (Exception ex)
                        {

                            model.Status = GiftStatus.Deleted;
                            await GiftInfoBusiness.Update(model);
                            if (model.Status == GiftStatus.Deleted)
                            {
                                return Json(new { success = false, message = ex.Message});
                            }
                        }

                    }
                    giftInfoOpLog.OperType = OperType.Add;
                    giftInfoOpLog.GName = new ChangeModel { OriginValue = model.Name, CurrentValue = model.Name };
                    giftInfoOpLog.GID = model.ID;
                    giftInfoOpLog.GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[model.Status], CurrentValue = DataDict.GiftStatusDict[model.Status] };
                    giftInfoOpLog.GCategory = new ChangeModel { OriginValue = model.GiftCategoryName, CurrentValue = model.GiftCategoryName };
                    giftInfoOpLog.GItemNo = new ChangeModel { OriginValue = model.ItemNo, CurrentValue = model.ItemNo };
                    giftInfoOpLog.GStockCount = new ChangeModel { OriginValue = model.StockCount.ToString(), CurrentValue = model.StockCount.ToString() };
                    giftInfoOpLog.GOnLineTime = new ChangeModel { OriginValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss"), CurrentValue = model.OnlineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "至" + model.OfflineTime.Value.ToString("yyyy-MM-dd HH:mm:ss") };
                    giftInfoOpLog.GBonus = new ChangeModel { OriginValue = model.Bonus.ToString(), CurrentValue = model.Bonus.ToString() };
                    giftInfoOpLog.GLimitCount = new ChangeModel { OriginValue = model.MaxChangeCount.ToString(), CurrentValue = model.MaxChangeCount.ToString() };
                    giftInfoOpLog.GRank = new ChangeModel { OriginValue = model.OrderRank.ToString(), CurrentValue = model.OrderRank.ToString() };
                    giftInfoOpLog.GMarketPrice = new ChangeModel { OriginValue = model.MarketPrice?.ToString(), CurrentValue = model.MarketPrice?.ToString() };
                    giftInfoOpLog.GCardType = new ChangeModel { OriginValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "", CurrentValue = model.MallCardTypeList != null ? string.Join(",", model.MallCardTypeList.Select(e => e.Name)) : "" };
                    giftInfoOpLog.GShowModel = new ChangeModel { OriginValue = model.IsNotShowInGiftList ? "隐藏" : "展示", CurrentValue = model.IsNotShowInGiftList ? "隐藏" : "展示" };
                    giftInfoOpLog.LimitStockType = new ChangeModel { OriginValue = model.LimitStockType.Description(), CurrentValue = model.LimitStockType.Description() };
                    giftInfoOpLog.LimitCount = new ChangeModel { OriginValue = model.LimitCount.ToString(), CurrentValue = model.LimitCount.ToString() };
                    giftInfoOpLog.LimitStockCount = new ChangeModel { OriginValue = model.LimitStockCount.ToString(), CurrentValue = model.LimitStockCount.ToString() };
                }
                giftInfoOpLog.OperatorTime = DateTime.Now;
                await GiftInfoOpLogBusiness.Add(giftInfoOpLog);

                return Json(new { success = true, ID = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #endregion

        #region 导出
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="ordersList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftList)]
        public async Task<ActionResult> ExportList(long mallID, string keyword, string CateName, DateTime? StartTime, DateTime? EndTime, string jsFunc, GiftStatus? status, GiftPayType? payType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10, int IsSupportExpress = 0,bool? IsMPGift = null,GiftType? giftType = null)
        {
            #region 直接下载
            try
            {
                if (EndTime.HasValue)
                {
                    EndTime = EndTime.Value.AddDays(1);
                }
                var list =await GiftInfoBusiness.GetGiftInfoList(mallID, StartTime, EndTime, keyword, status, payType, sortBy, sortDirection, pageIndex, int.MaxValue, CateName: CateName, IsMPGift: IsMPGift, giftType: giftType);
                var dt = GetGiftsTable(list);
                // 数量校验
                if (dt.Rows.Count < list.Count)
                {
                    return null;
                }
                var sheet = ExcelUtil.ExportWorkbookByHeaderRowBold(dt);
                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                sheet.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                return File(ms, "applicationnd.ms-excel", string.Format("{0}_{1}.xls", "礼品列表", DateTime.Now.ToString("yyyyMMddHHmmss")));
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        /// <summary>
        /// 导出商品列表信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetGiftsTable(List<GiftInfo> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("礼品编号", typeof(string));
            dt.Columns.Add("礼品名称", typeof(string));
            dt.Columns.Add("归属分类", typeof(string));
            dt.Columns.Add("列表展示", typeof(string));
            dt.Columns.Add("客服台礼品", typeof(string));
            dt.Columns.Add("剩余库存数", typeof(string));
            dt.Columns.Add("库存来源", typeof(string));
            dt.Columns.Add("支付方式", typeof(string));
            dt.Columns.Add("所需积分", typeof(string));
            dt.Columns.Add("需支付金额", typeof(string));
            dt.Columns.Add("物流方式", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            dt.Columns.Add("上架时间", typeof(string));
            dt.Columns.Add("下架时间", typeof(string));
            dt.Columns.Add("兑换开始时间", typeof(string));
            dt.Columns.Add("兑换结束时间", typeof(string));
            dt.Columns.Add("限购数量", typeof(string));
            dt.Columns.Add("会员等级限制", typeof(string));
            dt.Columns.Add("初次上架时间", typeof(string));
            if (list != null)
            {
                foreach (var gift in list)
                {

                    DataRow dr = dt.NewRow();
                    dr["礼品编号"] = gift.ID;
                    dr["礼品名称"] = gift.Name;
                    dr["归属分类"] = gift.GiftCategoryName;
                    dr["列表展示"] = gift.IsNotShowInGiftList ? "隐藏" : "展示";
                    dr["客服台礼品"] = gift.IsMPGift ? "是" : "否";
                    dr["剩余库存数"] = gift.CouponCount;
                    dr["库存来源"] = DataDict.GiftTypeDict[gift.GiftType];
                    dr["支付方式"] = gift.PayType.Description();
                    dr["所需积分"] = gift.Bonus;
                    dr["需支付金额"] = gift.PayType == GiftPayType.BonusPayment? "0": gift.PayMoney.ToString("F2");
                    dr["物流方式"] = gift.ExpressType == ExpressType.Express? "快递" : "自提";
                    dr["状态"] = (gift.OfflineTime.Value < DateTime.Now && gift.Status == GiftStatus.Normal) ? "已过期" : Mc.Gift.MP.Business.DataDict.GiftStatusVDict[gift.Status];
                    dr["上架时间"] = gift.OnlineTime?.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["下架时间"] = gift.OfflineTime?.ToString("yyyy-MM-dd HH:mm:ss"); ;
                    dr["兑换开始时间"] = gift.ExchangeStartTime?.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["兑换结束时间"] = gift.ExchangeEndTime?.ToString("yyyy-MM-dd HH:mm:ss"); ;
                    dr["限购数量"] = gift.MaxChangeCount;
                    dr["会员等级限制"] = gift.MallCardTypeList==null|| gift.MallCardTypeList.Count()<=0 ? "无":string.Join(",",gift.MallCardTypeList.Select(x => x.Name));
                    dr["初次上架时间"] = gift.FirstOnlineTime?.ToString("yyyy-MM-dd HH:mm:ss")?? "";
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        #endregion

        #region  调整卡级
        public async Task<Tuple<List<MallCardType>, List<DiscountPrice>>> ChangeCardTypeName(List<MallCardType> cardTypes, List<DiscountPrice> discountPrices, long mallID)
        {
            #region 会员专享
            var vipCardTypes = cardTypes?.Where(x => x.IsVipCard)?.Select(x => x.ID)?.ToList();
            var mallCardTypes = cardTypes?.Where(x => !x.IsVipCard)?.Select(x => x.ID)?.ToList();
            #endregion

            #region 会员价
            var vipDiscountPrices = discountPrices?.Where(x => x.IsVipCard)?.Select(x => x.ID)?.ToList();
            var cardDiscountPrices = discountPrices?.Where(x => !x.IsVipCard)?.Select(x => x.ID)?.ToList();
            #endregion
            #region 付费会员卡级名称调整
            if ((vipCardTypes != null && vipCardTypes.Count > 0) || (vipDiscountPrices != null && vipDiscountPrices.Count > 0))
            {
                var vipConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
                {
                    MallID = mallID
                });

                if (vipConfig.Code == 1 && vipConfig.Data.CardLevelList != null)
                {
                    if (vipCardTypes != null && vipCardTypes.Count > 0)
                    {
                        //var newVipCardTypes = vipConfig.Data.CardLevelList.Where(x => vipCardTypes.Contains(x.ID)).ToList();
                        foreach (var item in cardTypes)
                        {
                            if (!item.IsVipCard)
                            {
                                continue;
                            }
                            var newItem = vipConfig.Data.CardLevelList.FirstOrDefault(x => x.ID == item.ID);
                            if (newItem == null)
                            {
                               // cardTypes.Remove(item);
                            }
                            else
                            {
                                item.Name = $"{newItem.CardLevelName}({vipConfig.Data.Name})";


                            }
                        }
                    }
                    if (vipDiscountPrices != null && vipDiscountPrices.Count > 0)
                    {

                        foreach (var item in discountPrices)
                        {
                            if (!item.IsVipCard)
                            {
                                continue;
                            }
                            var newItem = vipConfig.Data.CardLevelList.FirstOrDefault(x => x.ID == item.ID);
                            if (newItem == null)
                            {
                                //cardTypes.Remove(item);
                            }
                            else
                            {
                                item.Name = $"{newItem.CardLevelName}({vipConfig.Data.Name})";


                            }
                        }
                    }
                }
            }
            #endregion
            if ((mallCardTypes != null && mallCardTypes.Count > 0) || (cardDiscountPrices != null && cardDiscountPrices.Count > 0))
            {
                var cardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
                {
                    MallID = mallID
                });
                if (cardConfigRes.Code == 1 && cardConfigRes.Data != null)
                {
                    if (mallCardTypes != null && mallCardTypes.Count > 0) 
                    {
                        foreach (var item in cardTypes)
                        {
                            if (item.IsVipCard)
                            {
                                continue;
                            }
                            var newItem = cardConfigRes.Data.FirstOrDefault(x => x.ID == item.ID);
                            if (newItem == null)
                            {
                               // cardTypes.Remove(item);
                            }
                            else
                            {
                                item.Name = newItem.Title;


                            }
                        }
                    }

                    if (cardDiscountPrices != null && cardDiscountPrices.Count > 0) 
                    {
                        foreach (var item in discountPrices)
                        {
                            if (item.IsVipCard)
                            {
                                continue;
                            }
                            var newItem = cardConfigRes.Data.FirstOrDefault(x => x.ID == item.ID);
                            if (newItem == null)
                            {
                               // cardTypes.Remove(item);
                            }
                            else
                            {
                                item.Name = newItem.Title;
                            }
                        }

                    }
                }
            }

            return new Tuple<List<MallCardType>, List<DiscountPrice>>(cardTypes, discountPrices);
        }
        #endregion
        #region 验证新增礼品数据
        /// <summary>
        /// 验证礼品数据
        /// </summary>
        /// <returns></returns>
        public Tuple<bool, string> CheckGiftInfo(GiftInfo gift)
        {
            if (string.IsNullOrEmpty(gift.Name)) 
            {
                return new Tuple<bool, string>(false, "请输入礼品名称！");
            }
            if (gift.StockCount<=0) {
                return new Tuple<bool, string>(false, "请输入礼品库存！");
            }
            if (gift.Photos==null|| gift.Photos.Count<=0) {
                return new Tuple<bool, string>(false, "请上传礼品图片！");
            }
            if(gift.IsHaveThumbnail){
                if (string.IsNullOrEmpty(gift.Thumbnail)) {
                    return new Tuple<bool, string>(false, "请上传列表图片！");
                }
            }
            if (gift.IsShowTakePlace) {
                if (string.IsNullOrEmpty(gift.TakePlace)) {
                    return new Tuple<bool, string>(false, "请输入领取/兑换地点！");
                }
            }
            if (gift.ExpressType == ExpressType.SelfPickUp)
            { //自提验证券
                if (gift.VoucherCoupons == null || gift.VoucherCoupons.Count <= 0)
                {
                    return new Tuple<bool, string>(false, "请选择投放的券！");
                }
                foreach (var item in gift.VoucherCoupons)
                {
                    if (item.Count* gift.StockCount>item.LockCount)
                    {
                        return new Tuple<bool, string>(false, "券数据异常！");
                    }
                }
            }
            if (!gift.OnlineTime.HasValue) {
                return new Tuple<bool, string>(false, "请选择上架时间！");
            }
            if (!gift.OfflineTime.HasValue)
            {
                return new Tuple<bool, string>(false, "请选择下架时间！");
            }
            if (!gift.ExchangeStartTime.HasValue)
            {
                return new Tuple<bool, string>(false, "请选择兑换开始时间！");
            }
            if (!gift.ExchangeEndTime.HasValue)
            {
                return new Tuple<bool, string>(false, "请选择兑换结束时间！");
            }
            if (gift.IsNeedCard.HasValue&&gift.IsNeedCard.Value) {
                if (gift.MallCardTypeList==null|| gift.MallCardTypeList.Count<=0) {
                    return new Tuple<bool, string>(false, "请选择对应的会员类型！");
                }
            }
            if (gift.IsOpenDiscount)
            {
                if (gift.DiscountPrices == null || gift.DiscountPrices.Count <= 0)
                {
                    return new Tuple<bool, string>(false, "请输入对应的会员优惠价！");
                }
                foreach (var item in gift.DiscountPrices)
                {
                    if (item.Bonus > gift.Bonus)
                    {
                        return new Tuple<bool, string>(false, "不能高于默认积分值！");
                    }
                }
            }
            return new Tuple<bool, string>(true,"");
        }
        #endregion

        #region 验证图片地址
        /// <summary>
        /// 验证图片地址
        /// </summary>
        /// <returns></returns>
        public Tuple<bool, string> checkImage(GiftInfo gift) {
            if (!string.IsNullOrEmpty(gift.Thumbnail)) {
                if (gift.Thumbnail.Equals("sp_mall/undefined")) { 
                    return new Tuple<bool, string>(false, "列表图片地址错误，请删除成功上传");
                }
            }
            if (gift.ShareContent!=null&&!string.IsNullOrEmpty(gift.ShareContent.Photo)) {
                if (gift.ShareContent.Photo.Equals("sp_mall/undefined")) {
                    return new Tuple<bool, string>(false, "分享信息图片地址错误，请删除成功上传");
                }
            }
            if (gift.Photos!=null&&gift.Photos.Count>0) {
                for (int i = 0; i < gift.Photos.Count; i++)
                {
                    var photo = gift.Photos[i];
                    if (photo.Equals("sp_mall/undefined"))
                    {
                        return new Tuple<bool, string>(false, $"第{i+1}张礼品图片地址错误，请删除成功上传");
                    }
                }
            }
            return new Tuple<bool, string>(true,"");
        }
        #endregion

        #region 批量更新
        /// <summary>
        /// 更改礼品状态
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.GiftEdit)]
        public async Task<JsonResult> BatchUpdateStatus(long MallID, string Gifts, GiftStatus? status)
        {
            if (!CheckMallPermission(MallID))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            if (status == null || (status != GiftStatus.Normal && status != GiftStatus.Freezed))
            {
                return Json(new { success = false, message = "参数异常" });
            }
           

            if (string.IsNullOrEmpty(Gifts)) {
                return Json(new { success = false, message = "请选择操作的礼品" });
            }
            List<BatchUpdateStatusGiftInfo> BatchUpdateStatusGifts = new List<BatchUpdateStatusGiftInfo>();
            try
            {
                BatchUpdateStatusGifts = JsonConvert.DeserializeObject<List<BatchUpdateStatusGiftInfo>>(Gifts);
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "参数异常" });
            }
            if (BatchUpdateStatusGifts == null || BatchUpdateStatusGifts.Count <= 0)
            {
                return Json(new { success = false, message = "请选择操作的礼品" });
            }

            List<string> message = new List<string>();
            foreach (var item in BatchUpdateStatusGifts)
            {
                var result = await UpdateStatus_v2(MallID, item.ID, status);
                if (!result.Item1)
                {
                    message.Add($"{item.Name}:{result.Item2}");
                }
            }
            if (message.Count <= 0)
            {
                return Json(new { success = true});
            }
            return Json(new { success = false, message = string.Join("<br><br>", message) });
        }


        public async Task<Tuple<bool, string>> UpdateStatus_v2(long MallID, long ID, GiftStatus? status)
        {
            if (!status.HasValue)
            {
                return new Tuple<bool, string>(false, "无效的状态");
            }
            var old = await GiftInfoBusiness.GetGiftInfoDetail(ID, MallID);
            if (old == null)
            {
                return new Tuple<bool, string>(false, "礼品不存在");
            }
            if (old.Status == GiftStatus.Deleted)
            {
                return new Tuple<bool, string>(false, "当前礼品已经删除，刷新列表重试");
            }
            if (old.VoucherCoupons != null && old.VoucherCoupons.Any(x => string.IsNullOrEmpty(x.CardVoucherRealID)))
            {
                return new Tuple<bool, string>(false, "礼品券投放失败,无法修改状态");
            }
            if (old.Status == status)
            {
                return new Tuple<bool, string>(false, $"当前选中的礼品{DataDict.OperateGiftStatusDict[old.Status]}，无需重复操作");
            }
            await GiftInfoBusiness.UpdateGiftStatus(ID, status.Value, old, new UpdatorModel()
            {
                ID = Identity.CMSUser.ID,
                Name = Identity.CMSUser.Name
            });
            var GiftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = MallID,
                OperatorID = Identity.CMSUser.ID,
                OperatorName = Identity.CMSUser.Name,
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = ID,
                GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[old.Status], CurrentValue = DataDict.GiftStatusDict[status.Value] }
            };
            await GiftInfoOpLogBusiness.Add(GiftInfoOpLog);
            return new Tuple<bool, string>(true,"");
        }
        #endregion
    }
}