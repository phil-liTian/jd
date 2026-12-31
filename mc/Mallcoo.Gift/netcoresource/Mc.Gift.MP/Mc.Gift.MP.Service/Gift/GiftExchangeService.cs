using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Order;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public class GiftExchangeService : BaseService
    {
        private GiftInfoRepo giftInfoRepo;

        private GiftOrderRepo giftOrderRepo;

        private GiftOrderLogRepo giftOrderLogRepo;
        public GiftExchangeService(GiftInfoRepo _giftInfoRepo, GiftOrderRepo _giftOrderRepo, GiftOrderLogRepo _giftOrderLogRepo) {
            giftInfoRepo = _giftInfoRepo;
            giftOrderRepo = _giftOrderRepo;
            giftOrderLogRepo = _giftOrderLogRepo;
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BasePageResponse<GiftInfoModel>> GetExchangePageList(GiftInfoListRequest request)
        {
            var giftInfoRes = await Mc.Gift.Client.APIClient.GetInstance.GetListAsync(request);
            if (giftInfoRes.Code != 1) {
                return new BasePageResponse<GiftInfoModel>()
                {
                    Code = giftInfoRes.Code,
                    Message = giftInfoRes.Message
                };
            }
            return new BasePageResponse<GiftInfoModel>() {
                Data = giftInfoRes.Data,
                Count= giftInfoRes.Count
            };
        }


        #region 前置校验礼品
        /// <summary>
        /// 礼品兑换的前置校验（对外）
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public async Task<BaseResponse<object>> PreCheckForExchangeGift(BaseIDRequest request)
        {
            var result = await CheckForExchangeGift(request.MallID, request.ID);
            return new BaseResponse<object>()
            {
                Code= result.Item1?1:0,
                Message = result.Item2,
                Data = result.Item3
            };
        }
        /// <summary>
        /// 礼品兑换的前置校验
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string, object>> CheckForExchangeGift(long mallid, long gid)
        {
            var gift = await giftInfoRepo.GetGiftInfo(gid);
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
                        if (e.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                        {//判断是商户核销的券，不能直接核销
                            result = new Tuple<bool, string, object>(false, "此礼品中的券由商户核销，请关闭兑换并核销功能", null);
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
                                DateTime dateBegin = new DateTime(now.Year, now.Month, now.Day) + e.DelayEffectiveTime;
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
        /// 更新券的使用状态
        /// </summary>
        /// <returns></returns>
        public async Task<GiftOrder> updateUse(long id, bool IsUse, string UseMessage)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == id);
            var updator = Builders<GiftOrder>.Update.Set(e => e.IsUse, IsUse).Set(e => e.UseMessage, UseMessage)
                .Set(e => e.UseTime, DateTime.Now);
            return await giftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }
        /// <summary>
        /// 礼品兑换
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <param name="count"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        public async Task<BaseResponse<DoExchangeModel>> DoExchange(DoExchangeRequest request)
        {
            // 查询会员信息
            var err = "";
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                CardNO = request.CardNo,
                Mobile = request.Mobile,
                ISRealBonus = true
            });
            if (mallCard.Code != 1 || mallCard.Data == null)
            {
                err = "会员服务暂不可用，如有疑问请联系客服";
            }
            var result = await CheckForExchangeGift(request.MallID, request.ID);
            if (!result.Item1)
            {
                return new BaseResponse<DoExchangeModel>()
                {
                    Code=0,
                    Message= result.Item2
                };
            }
            var resResult = await Mc.Gift.Client.APIClient.GetInstance.ExchangeForMp(new ExchangeRequest
            {
                Count = request.Count,
                DataSource = Mall.Enum.DataSource.Web,
                GID = request.ID,
                MallID = request.MallID,
                UID = mallCard.Data.UID,
                ExchangeSource = ExchangeSource.MpBackground,
                Operator = CurrentUser.UserName,
                OperatorId = CurrentUser.UserId,
                Remarks=request.Remarks
            });
            if (resResult.Code == 0)// 失败
            {
                err = resResult.Message;
            }
            if (!string.IsNullOrEmpty(err))
            {
                return new BaseResponse<DoExchangeModel>()
                {
                    Code = 0,
                    Message = err
                };
            }
            #region 判断是否立即核销券
            var gift = await giftInfoRepo.GetGiftInfo(request.ID); ;
            var _ = Task.Run(async () =>
            {
                if (gift.ExpressType == ExpressType.SelfPickUp && gift.IsMPGift && gift.IsMPGiftUseNow)//立即核销
                {
                    var order =  await giftOrderRepo.GetAsync(resResult.OrderID.Value, readPreference: ReadPreference.Primary);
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
                            OperatorID = CurrentUser.UserId,
                            OperatorName = CurrentUser.UserName,
                            OrderNo = order.OrderNo
                        });
                        if (useRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        { //核销成功
                            await giftOrderLogRepo.InsertAsync(new GiftOrderLog()
                            {
                                CreateTime = DateTime.Now,
                                GiftID = order.GiftID,
                                MallID = order.MallID,
                                Mobile = order.Mobile,
                                OrderID = order.ID,
                                OrderNo = order.OrderNo,
                                Status = GiftOrderLogStatus.MPCouponUse,
                                UID = CurrentUser.UserId,
                                UserName = CurrentUser.UserName,
                                OperationDesc = "核销券成功",
                            });
                            await updateUse(order.ID, true, "");
                            // return Json(new { success = true, message = "兑换并核销成功" });
                        }
                        else
                        {
                            await giftOrderLogRepo.InsertAsync(new GiftOrderLog()
                            {
                                CreateTime = DateTime.Now,
                                GiftID = order.GiftID,
                                MallID = order.MallID,
                                Mobile = order.Mobile,
                                OrderID = order.ID,
                                OrderNo = order.OrderNo,
                                Status = GiftOrderLogStatus.MPCouponUse,
                                UID = CurrentUser.UserId,
                                UserName = CurrentUser.UserName,
                                OperationDesc = "核销券失败",
                                ThirdLog = useRes.Message
                            });
                            await updateUse(order.ID, false, useRes.Message);
                            // return Json(new { success = false, message = $"兑换成功，券核销失败({useRes.Message})" });
                        }
                    }
                }
            });
            #endregion
            return new BaseResponse<DoExchangeModel>()
            {
                Code = 1,
                Data = new DoExchangeModel() {
                    OrderId = resResult.OrderID.Value,
                    IsMPGiftUseNow = (gift.ExpressType == ExpressType.SelfPickUp && gift.IsMPGift && gift.IsMPGiftUseNow)
                },
                Message = "兑换成功"
            };
        }
        /// <summary>
        /// 获取会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<BaseResponse<object>> GetCardInfo(CardInfoRequest request)
        {
            // 查询会员信息
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                CardNO = request.CardNo,
                Mobile = request.Mobile,
                ISRealBonus = true
            });
            if (mallCard.Code != 1 || mallCard.Data == null)
            {
                return new BaseResponse<object>()
                {
                    Code=0,
                    Message= "会员不存在或会员被冻结，有疑问请联系客服！"
                };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                UID = mallCard.Data.UID
            });
            if (userRes.Code != 1 || userRes.Data == null)
            {
                return new BaseResponse<object>()
                {
                    Code = 0,
                    Message = "用户不存在或会员被冻结，有疑问请联系客服！"
                };
            }
            return new BaseResponse<object>()
            {
                Code = 1,
                Data= new
                {
                    CardNo = mallCard.Data.CardNo,
                    Level = mallCard.Data.CardTitle,
                    CreateTime = mallCard.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Bonus = mallCard.Data.Bonus.ToString("F0"),
                    NickName = userRes.Data.NickName
                }
            };
        }

        /// <summary>
        /// 获取券的状态
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse<object>> GetCouponUseStatus(BaseIDRequest request)
        {
            var order = await giftOrderRepo.GetAsync(request.ID, readPreference: ReadPreference.Primary);
            if (order == null)
            {
                return new BaseResponse<object>()
                {
                    Code=0,
                    Message= "参数异常"
                };
            }
            if (order.IsUse == null)
            {
                return new BaseResponse<object>()
                {
                    Code =1,
                    Data = new
                    {
                        IsUseRes = false
                    }
                };
            }
            return new BaseResponse<object>()
            {
                Code = 1,
                Data = new
                {
                    IsUseRes = true,
                    IsUse = order.IsUse.Value,
                },
                Message = order.IsUse.Value ? "兑换并核销成功" : $"兑换成功，券核销失败({order.UseMessage})"
            };
        }
    }
}
