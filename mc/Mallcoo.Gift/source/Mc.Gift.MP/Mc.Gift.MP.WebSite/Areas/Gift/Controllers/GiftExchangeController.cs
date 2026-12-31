using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Gift.MP.WebSite.Controllers;
using System.Threading.Tasks;
using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.MP.Business;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.WebSite.Util;
using Mc.Gift.MP.WebSite.Filters;
using Mc.CardVoucher.Enum;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Controllers
{
    public class GiftExchangeController : BaseController
    {
        #region 客服台积分换礼
        [CheckPermission(PermissionList.MpExchangeGiftList)]
        public ActionResult List(long MallID)
        {
            ViewBag.MallID = MallID;
            return View();
        }


        public async Task<PartialViewResult> ListView(long mallID, string keyword, GiftType? giftType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var giftInfoList = await Mc.Gift.Client.APIClient.GetInstance.GetListAsync(new ClientApp.Service.ContractModel.GiftInfoListRequest
            {
                MallID = mallID,
                PageIndex = pageIndex,
                PageSize = pageSize,
                IsMPGift = true,
                KeyWord = keyword,
                GiftType = giftType
            });

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)giftInfoList.Count, jsFunc + "({0})");
            return PartialView(giftInfoList.Data);
        }

        public async Task<JsonResult> getGiftDetail(long giftId) 
        {
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(giftId);
            if (gift==null) {
                return Json(new
                {
                    success =false,
                   err="获取礼品失败"
                });
            }
            else {
                return Json(new
                {
                    success = true,
                    d = new
                    {
                        id = gift.ID,
                        price = gift.MPPrice,
                        name = gift.Name,
                        isUseNow = gift.IsMPGiftUseNow,
                    }
                });
            }

        }
        #endregion

        #region 前置校验礼品
        /// <summary>
        /// 礼品兑换的前置校验（对外）
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public async Task<JsonResult> PreCheckForExchangeGift(long mallid, long gid)
        {
            if (!CheckMallPermission(mallid))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            var result = await CheckForExchangeGift(mallid, gid);
            return Json(new { success = result.Item1, message =result.Item2,data= result.Item3});
        }
        /// <summary>
        /// 礼品兑换的前置校验
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string,object>> CheckForExchangeGift(long mallid, long gid)
        {
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(gid,mallid);
            if (gift==null) {
                return new Tuple<bool, string, object>(false, "礼品不存在", null);
            }
            var result = new Tuple<bool, string, object>(true, "", new
            {
                id = gift.ID,
                price = gift.MPPrice,
                name = gift.Name,
                isUseNow = gift.IsMPGiftUseNow ? 1 : 0,
            });
            if (gift.ExpressType == ExpressType.SelfPickUp && gift.IsMPGift && gift.IsMPGiftUseNow)//立即核销
            {
                List<MutiVoucherCoupon> coupons = null;
                if (gift.VoucherCoupon != null)
                {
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
                if (gift.VoucherCoupons != null && gift.VoucherCoupons.Count > 0)
                {
                    coupons = gift.VoucherCoupons;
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
                        var now = DateTime.Now;
                        if (e.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification) {//判断是商户核销的券，不能直接核销
                            result = new Tuple<bool, string,object>(false, "此礼品中的券由商户核销，请关闭兑换并核销功能",null);
                        }
                        else if (e.IndateType == Mc.CouponCenter.Enum.IndateType.Fixed)//固定时间
                        {
                            if (e.FixedDateBegin > now || e.FixedDateEnd <= now)//券有效期开始时间大于当前时间   ||   券有效期的结束时间小于当前时间
                            {
                                result = new Tuple<bool, string, object>(false, "此礼品中的券有效期不在礼品兑换有效期之内，请调整礼品兑换有效期或关闭兑换并核销功能", null);
                                return;
                            }
                        }
                        else if (e.IndateType == Mc.CouponCenter.Enum.IndateType.RelativeDays)//相对有效期（多少天）
                        {
                       
                            if (e.DelayEffectiveDays > 0)//延后生效天数大于0不能立即核销
                            {
                                result = new Tuple<bool, string, object>(false, "此礼品中的券有效期不在礼品兑换有效期之内，请调整礼品兑换有效期或关闭兑换并核销功能", null);
                                return;
                            }
                            else 
                            {
                                DateTime dateBegin = new DateTime(now.Year,now.Month,now.Day) + e.DelayEffectiveTime;
                                if (dateBegin > now) //当天生效的时分秒大于当前时间
                                {
                                    result = new Tuple<bool, string, object>(false, "此礼品中的券有效期不在礼品兑换有效期之内，请调整礼品兑换有效期或关闭兑换并核销功能", null);
                                    return;
                                }
                                else if (e.EffectiveDays <= 1)//有效天数是当前，判断结束时间
                                {
                                    DateTime endBegin = new DateTime(now.Year, now.Month, now.Day) + e.EffectiveTime;
                                    if (endBegin < now)//当天有效的时分秒小于当前时间
                                    {
                                        result = new Tuple<bool, string, object>(false, "此礼品中的券有效期不在礼品兑换有效期之内，请调整礼品兑换有效期或关闭兑换并核销功能", null);
                                        return;
                                    }
                                }

                            }
                        }
                    });
                }
            }
            return result;
        }
        #endregion
        /// <summary>
        /// 礼品兑换
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <param name="count"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.MpExchangeGift)]
        public async Task<JsonResult> DoExchange(long mallid, long gid, int count, string cardNo, string mobile,string remarks)
        {
            // 查询会员信息
            var err = "";
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = mallid,
                CardNO = cardNo,
                Mobile = mobile,
                ISRealBonus = true
            });
            if (mallCard.Code != 1 || mallCard.Data == null)
            {
                err = "会员服务暂不可用，如有疑问请联系客服";
            }
            var result = await CheckForExchangeGift(mallid, gid);
            if (!result.Item1) 
            {
                return Json(new { success = result.Item1, message = result.Item2 });
            }
            var resResult = await Mc.Gift.Client.APIClient.GetInstance.ExchangeForMp(new ClientApp.Service.ContractModel.ExchangeRequest
            {
                Count = count,
                DataSource = Mall.Enum.DataSource.Web,
                GID = gid,
                MallID = mallid,
                UID = mallCard.Data.UID,
                ExchangeSource = ExchangeSource.MpBackground,
                Operator = Identity.CMSUser.Name,
                OperatorId = Identity.CMSUser.ID,
                Remarks = remarks
            }) ;
            if (resResult.Code == 0)// 失败
            {
                err = resResult.Message;
            }
            if (!string.IsNullOrEmpty(err))
            {
                return Json(new { success = false, message = err });
            }
            #region 判断是否立即核销券
            var gift = await GiftInfoBusiness.GetGiftInfoDetail(gid);
            var _ = Task.Run(async () =>
            {
                if (gift.ExpressType == ExpressType.SelfPickUp && gift.IsMPGift && gift.IsMPGiftUseNow)//立即核销
                {
                    var order = await GiftOrderBussiness.GetGiftOrder(resResult.OrderID.Value);
                    if (order.CouponList != null && order.CouponList.Count > 0)
                    {
                        await Task.Delay(2000);
                        var useRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                        {
                            MallID = order.MallID,
                            MallName = order.MallName,
                            IsAllSuccess = true,
                            ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                            ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                            UseInfoList = order.CouponList.Select(x => new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input()
                            {
                                VCode = x.MallCooVCode
                            }).ToList(),
                            OperatorID = Identity.CMSUser.ID,
                            OperatorName = Identity.CMSUser.Name,
                            OrderNo = order.OrderNo
                        });
                        if (useRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        { //核销成功
                            await GiftOrderLogBusiness.InsertAsync(new GiftOrderLog()
                            {
                                CreateTime = DateTime.Now,
                                GiftID = order.GiftID,
                                MallID = order.MallID,
                                Mobile = order.Mobile,
                                OrderID = order.ID,
                                OrderNo = order.OrderNo,
                                Status = GiftOrderLogStatus.MPCouponUse,
                                UID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                                OperationDesc = "核销券成功",
                            });
                            await GiftOrderBussiness.updateUse(order.ID, true, "");
                           // return Json(new { success = true, message = "兑换并核销成功" });
                        }
                        else
                        {
                            await GiftOrderLogBusiness.InsertAsync(new GiftOrderLog()
                            {
                                CreateTime = DateTime.Now,
                                GiftID = order.GiftID,
                                MallID = order.MallID,
                                Mobile = order.Mobile,
                                OrderID = order.ID,
                                OrderNo = order.OrderNo,
                                Status = GiftOrderLogStatus.MPCouponUse,
                                UID = Identity.CMSUser.ID,
                                UserName = Identity.CMSUser.Name,
                                OperationDesc = "核销券失败",
                                ThirdLog = useRes.Message
                            });
                            await GiftOrderBussiness.updateUse(order.ID, false, useRes.Message);
                            // return Json(new { success = false, message = $"兑换成功，券核销失败({useRes.Message})" });
                        }
                    }
                }
            });
            #endregion
            return Json(new { success = true,orderId= resResult.OrderID.Value , isMPGiftUseNow = (gift.ExpressType == ExpressType.SelfPickUp && gift.IsMPGift && gift.IsMPGiftUseNow), message="兑换成功" });
        }

        public async Task<JsonResult> GetCardInfo(long mallid,  string cardNo, string mobile)
        {
            if (!CheckMallPermission(mallid))
            {
                return Json(new { success = false, message = "您无权限操作该商场" });
            }
            // 查询会员信息
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = mallid,
                CardNO = cardNo,
                Mobile = mobile,
                ISRealBonus = true
            });
            if (mallCard.Code != 1 || mallCard.Data == null)
            {
                return Json(new { success = false, message = "会员不存在或会员被冻结，有疑问请联系客服！" });
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = mallid,
                UID = mallCard.Data.UID
            });
            if (userRes.Code != 1 || userRes.Data == null) {
                return Json(new { success = false, message = "用户不存在或会员被冻结，有疑问请联系客服！" });
            }
            return Json(new { success = true,d= new {
                CardNo= mallCard.Data.CardNo,
                Level=mallCard.Data.CardTitle,
                CreateTime=mallCard.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Bonus = mallCard.Data.Bonus.ToString("F0"),
                NickName=userRes.Data.NickName
            } });
        }

        /// <summary>
        /// 获取券的状态
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> getCouponUseStatus(long mallId,long orderId) 
        {
            var order = await GiftOrderBussiness.GetGiftOrder(orderId);
            if (order==null) {
                return Json(new { success = false , message="参数异常" });
            }
            if (order.IsUse==null) 
            {
                return Json(new { success = true,isUseRes=false });
            }
            return Json(new { success = true, isUseRes = true, isUse= order.IsUse.Value, message = order.IsUse.Value ? "兑换并核销成功": $"兑换成功，券核销失败({order.UseMessage})" });
        }
    }
}