using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Gift.GiftService
{
    /// <summary>
    /// 补发券服务
    /// </summary>
    [DisallowConcurrentExecution]
    public class ReissuedCouponJob:IJob
    {
        log4net.ILog log = log4net.LogManager.GetLogger("");

        private GiftInfoRepo giftInfoRepo = RepositoryContainer.Resolve<GiftInfoRepo>();
        private GiftOrderRepo giftOrderRepo = RepositoryContainer.Resolve<GiftOrderRepo>();
        private GiftOrderLogRepo giftOrderLogRepo = RepositoryContainer.Resolve<GiftOrderLogRepo>();

        public async void Execute(IJobExecutionContext context)
        {
            var mallids = ConfigurationManager.AppSettings["Need_Use_ReissuedCoupon_Mallids"];
            if (mallids == null || string.IsNullOrEmpty(mallids.ToString()))
            {
                return;
            }
            var mallIDs = Array.ConvertAll(mallids.Split(','), e =>
            {
                return Convert.ToInt64(e);
            });

            // 查询待补发的券
            var filter = GiftOrderRepo.Filter.Where(e => mallIDs.Contains(e.MallID) && e.CreateTime > DateTime.Now.Date.AddDays(-10) && e.SendCouponStatus == SendCouponStatus.SendCouponTimeout && e.ReTryTimes <= 3);

            var uidStr = ConfigurationManager.AppSettings["ReissuedCouponUID"];
            var uid = 0L;
            if (uidStr != null && long.TryParse(uidStr, out uid) && uid > 0)
            {
                filter = GiftOrderRepo.Filter.Where(e => e.SendCouponStatus == SendCouponStatus.SendCouponTimeout && e.ReTryTimes <= 3
                &&  e.UID == uid);
            }

            var orderList = await giftOrderRepo.GetListAsync(filter, limit: 100,sort: GiftOrderRepo.Sort.Ascending(e=>e.CreateTime));
            
            try
            {
                foreach(var order in orderList)
                {
                    // 直接补发券(幂等性)
                    var gift = await giftInfoRepo.GetAsync(e=>e.ID == order.GiftID);
                    if(gift == null||string.IsNullOrEmpty(gift.CardVoucherRealID))
                    {
                        log.Error($"礼品不存在：{gift.ID}-{gift.Name}");
                        continue;
                    }
                    if (order.RealCount <= 0)
                    {
                        log.Error($"礼品订单数量不正确：{gift.ID}-{gift.Name}-{order.RealCount}");
                        continue;
                    }
                    // 多张券发放
                    if (gift.VoucherCoupon != null)
                    {
                        gift.VoucherCoupons = new List<MutiVoucherCoupon> {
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




                    var userCouponList = new List<SendCoupon_UserInfo>();
                    foreach (var coupon in gift.VoucherCoupons)
                    {
                        for (int i = 0; i < order.RealCount; i++)
                        {
                            userCouponList.Add(new SendCoupon_UserInfo
                            {
                                CardNo = order.CardNo,
                                Mobile = order.Mobile,
                                PICMID = long.Parse(coupon.CardVoucherRealID),
                                UserID = order.UID,
                                UserName = order.UserName,
                                TraceID = order.ID.ToString() + "-n-" + coupon.ID + "-" + i,
                                BussinessID = order.OrderNo
                            });
                        }
                    }
                    try
                    {
                        var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                        {
                            MallID = order.MallID,
                            ReceiveState = ReceiveState.Receive,
                            ChangeChannel = CouponChangeChannelV2.PointsForGift,
                            IsAllSuccess = true,
                            ChangePlatform = CouponChangePlatformV2.Other,
                            UserList = userCouponList
                        });

                        if (couponResult.Code == APIClientCode.Success)
                        {
                            // log
                            var bf = couponResult.Data.Count(e => e.Code == APIClientCode.Success);
                            var yf = couponResult.Data.Count(e => e.Code == APIClientCode.CouponReceive);
                            if (bf > 0)
                            {
                                log.Error($"补发券结果:{order.OrderNo},{gift.Name},{order.Mobile},{order.CardNo},{order.GiftID},{order.RealFee},补发券{bf}张");
                                // 更新日志信息
                                order.SendCouponStatus = SendCouponStatus.SentCoupon;
                                order.Status = OrderStatus.Success;
                                await CommonService.InsertLog(order, GiftOrderLogStatus.ReSendCouponSuccess, "","补发券服务-补发券成功","补发券服务");
                            }

                            if (yf > 0)
                            {
                                log.Error($"已发券结果:{order.OrderNo},{gift.Name},{order.Mobile},{order.CardNo},{order.GiftID},{order.RealFee},已发券{yf}");
                                order.SendCouponStatus = SendCouponStatus.SentCoupon;
                                order.Status = OrderStatus.Success;
                                await CommonService.InsertLog(order, GiftOrderLogStatus.SendCouponSuccess, "", "补发券服务-已发券成功", "补发券服务");
                            }
                            
                            if (bf == 0 && yf == 0)
                            {
                                log.Error("补发券失败:" + string.Join(",", couponResult.Data.Select(e => e.CodeMsg)));
                                await CommonService.InsertLog(order, GiftOrderLogStatus.ReSendCouponFail, Newtonsoft.Json.JsonConvert.SerializeObject(couponResult), "补发券服务-补发券失败,"+ couponResult.Data.Select(e => e.CodeMsg), "补发券服务");
                            }
                            if (order.SendCouponStatus == SendCouponStatus.SentCoupon)
                            {
                                order.CouponList = couponResult.Data.Select(e => new CouponItem()
                                {
                                    CouponID = e.CVIID,
                                    ExpiredTime = e.OverdueTime,
                                    MallCooVCode = e.VCode
                                }).ToList();
                            }
                        }
                        else
                        {
                            log.Error($"补发券失败：{order.OrderNo}-{couponResult.Message}");
                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReSendCouponFail, Newtonsoft.Json.JsonConvert.SerializeObject(couponResult), "补发券服务-补发券失败," + couponResult.Message, "补发券服务");
                        }

                        var updator = Builders<GiftOrder>.Update.Set(e => e.Status, order.Status)
                                .Set(e => e.CouponList, order.CouponList).Inc(e => e.ReTryTimes, 1)
                                .Set(e => e.SendCouponStatus, order.SendCouponStatus).Set(e => e.UpdateTime, DateTime.Now);
                        await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter
                            .Where(e => e.ID == order.ID && e.SendCouponStatus != SendCouponStatus.SentCoupon), updator);
                    }
                    catch (Exception ex)
                    {
                        var updator = Builders<GiftOrder>.Update.Inc(e => e.ReTryTimes, 1).Set(e => e.UpdateTime, DateTime.Now);
                        await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), updator);

                        log.Error($"补发券服务-调用发券异常：{ex.ToString()}");
                        await CommonService.InsertLog(order, GiftOrderLogStatus.ReSendCouponFail, Newtonsoft.Json.JsonConvert.SerializeObject(ex), "补发券服务-补发券出现异常", "补发券服务");
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"补发券服务异常：{ex.ToString()}");
            }
         }
    }
}
