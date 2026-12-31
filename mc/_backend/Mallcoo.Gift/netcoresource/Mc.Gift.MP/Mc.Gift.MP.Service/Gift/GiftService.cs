using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Config;
using Mc.Gift.MP.ContractModel.Gift.Model.Info;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.ContractModel.Util;
using Mc.Gift.Repository;
using Mc.ZGDiscount.Service.ContractModel.DiscountCore;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CSharp.RuntimeBinder;
using Mc.CouponCenter.Enum;

namespace Mc.Gift.MP.Service.Gift
{
    public class GiftService : BaseService
    {
        MallGiftConfigRepo mallGiftConfigRepo;
        GiftInfoRepo giftInfoRepo;
        GiftInfoOpLogRepo giftInfoOpLogRepo;
        GiftStockNoticeRepo giftStockNoticeRepo;
        GiftOrderRepo giftOrderRepo;
        /// <summary>
        /// 依赖注入
        /// </summary>
        /// <param name="mallGiftConfigRepo"></param>
        public GiftService(GiftInfoRepo _giftInfoRepo, GiftInfoOpLogRepo _giftInfoOpLogRepo, MallGiftConfigRepo _mallGiftConfigRepo, GiftStockNoticeRepo _giftStockNoticeRepo, GiftOrderRepo _giftOrderRepo)
        {
            giftInfoRepo = _giftInfoRepo;
            giftInfoOpLogRepo = _giftInfoOpLogRepo;
            mallGiftConfigRepo = _mallGiftConfigRepo;
            giftStockNoticeRepo = _giftStockNoticeRepo;
            giftOrderRepo = _giftOrderRepo;
        }
        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <returns></returns>
        public async Task<BasePageResponse<GiftInfoModel>> GetGiftPageList(GiftPageListRequest request)
        {
            if (request.EndTime.HasValue)
            {
                request.EndTime = request.EndTime.Value.AddDays(1);
            }
            var list = await giftInfoRepo.GetList(request.MallID, request.StartTime, request.EndTime, request.Keyword, request.Status, request.PayType, request.SortBy, request.SortDirection, request.PageIndex, request.PageSize, CouponType.MallCooCoupon, request.CateName, request.IsMPGift, request.GiftType);
            var count = await giftInfoRepo.GetListCount(request.MallID, request.StartTime, request.EndTime, request.Keyword, request.Status, request.PayType, CouponType.MallCooCoupon, request.CateName, request.IsMPGift, request.GiftType);
            return new BasePageResponse<GiftInfoModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfo>, List<GiftInfoModel>>().Map(list),
                Count = count
            };
        }
        /// <summary>
        /// 获取导出数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftInfo>> GetGiftInfoExportList(GiftPageListRequest request)
        {
            return await giftInfoRepo.GetList(request.MallID, request.StartTime, request.EndTime, request.Keyword, request.Status, request.PayType, request.SortBy, request.SortDirection, 0, 0, CouponType.MallCooCoupon, request.CateName, request.IsMPGift, request.GiftType);
        }

        /// <summary>
        /// 变更权重
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateGiftRank(UpdateGiftStockRequest request)
        {
            var gift = await giftInfoRepo.GetGiftInfo(request.ID, request.MallID);
            if (gift == null)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "未获取到礼品"
                };
            }
            var giftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = request.MallID,
                OperatorID = CurrentUser?.UserId ?? 0,
                OperatorName = CurrentUser?.UserName ?? "",
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = request.ID
            };
            gift = await giftInfoRepo.UpdateGiftCount(request.ID, orderRank: request.Count, updator: new UpdatorModel()
            {
                ID = giftInfoOpLog.OperatorID,
                Name = giftInfoOpLog.OperatorName
            });
            if (gift == null)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "变更权重失败"
                };
            }
            giftInfoOpLog.GRank = new ChangeModel { OriginValue = gift.OrderRank.ToString(), CurrentValue = request.Count.ToString() };
            // 操作日志
            await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
            return new BaseResponse();
        }

        /// <summary>
        /// 变更库存
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateGiftStock(UpdateGiftStockRequest request)
        {
            var gift = await giftInfoRepo.GetGiftInfo(request.ID, request.MallID);
            if (gift == null)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "未获取到礼品"
                };
            }
            var giftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = request.MallID,
                OperatorID = CurrentUser?.UserId ?? 0,
                OperatorName = CurrentUser?.UserName ?? "",
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = request.ID
            };
            if (gift.CRMGiftNoCoupon == 1 || gift.ExpressType == ExpressType.Express)
            {
                gift = await giftInfoRepo.UpdateGiftCount(request.ID, stockCount: request.Count, updator: new UpdatorModel()
                {
                    ID = giftInfoOpLog.OperatorID,
                    Name = giftInfoOpLog.OperatorName
                });
                giftInfoOpLog.GStockCount = new ChangeModel { OriginValue = gift.StockCount.ToString(), CurrentValue = request.Count.ToString() };
                // 操作日志
                await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
            }
            else
            {
                try
                {

                    // 多券处理
                    var pubInCoupons = new List<PutInCouponEntity>();
                    if (gift.VoucherCoupons == null)
                    {
                        pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                        {
                            CardVoucherRuleID = gift.CardVoucherRuleID,
                            IsEDMaxGetInfinite = true,
                            IsEPMaxGetInfinite = true,
                            ID = long.Parse(gift.CardVoucherRealID),
                            StoreCount = request.Count,
                            EDMaxGet = gift.StockCount + request.Count,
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
                        foreach (var coupon in gift.VoucherCoupons)
                        {

                            pubInCoupons.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                            {
                                CardVoucherRuleID = long.Parse(coupon.ID),
                                IsEDMaxGetInfinite = true,
                                IsEPMaxGetInfinite = true,
                                ID = long.Parse(coupon.CardVoucherRealID),
                                StoreCount = (request.Count * coupon.Count),
                                EDMaxGet = gift.StockCount + (request.Count * coupon.Count),
                                EPMaxGet = gift.MaxChangeCount,
                                PutInChannelID = 10,
                                ThirdPartyID = gift.ID,
                                ThirdPartyItemID = coupon.ID + gift.ItemNo,
                                ThirdPartyName = gift.Name,
                                Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                            });
                            coupon.LockCount += request.Count * coupon.Count;
                        }
                    }

                    var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                    {
                        UpdatePutInCoupon = pubInCoupons,
                        MallID = request.MallID,
                        UserID = giftInfoOpLog.OperatorID,
                        UserName = giftInfoOpLog.OperatorName,
                    });
                    if (voucherRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        gift = await giftInfoRepo.UpdateGiftCount(request.ID, stockCount: request.Count, coupons: gift.VoucherCoupons, updator: new UpdatorModel()
                        {
                            ID = giftInfoOpLog.OperatorID,
                            Name = giftInfoOpLog.OperatorName
                        });
                        giftInfoOpLog.GStockCount = new ChangeModel { OriginValue = gift.StockCount.ToString(), CurrentValue = request.Count.ToString() };
                        // 操作日志
                        await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
                    }
                    else
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "投放库存修改失败," + voucherRes.Message
                        };
                    }
                }
                catch (Exception ex)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "投放库存修改失败," + ex.ToString()
                    };
                }
            }
            // 库存提醒
            if (gift.StockCount > 0)
            {
                var notRes = await DoGiftStockNotice(gift);
                if (!notRes.Item1)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "库存修改成功,库存提醒失败，失败原因" + notRes.Item2

                    };
                }
            }
            return new BaseResponse();
        }

        /// <summary>
        /// 变更积分
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateGiftBonus(UpdateGiftBonusRequest request)
        {
            var gift = await giftInfoRepo.GetGiftInfo(request.ID, request.MallID);
            if (gift == null || gift.Status != GiftStatus.Freezed || gift.GiftType != GiftType.MallCooGift)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "礼品不存在或不可修改积分!"
                };
            }
            if (gift.GiftType == GiftType.SyncGift)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "暂不支持!"
                };
            }
            if (request.Bonus < 0)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "积分必须大于等于0!"
                };
            }

            #region 混合支付积分可以等于0  2019年11月7日
            if (gift.IsOpenDiscount && gift.DiscountPrices != null && gift.DiscountPrices.Count > 0)
            {
                foreach (var item in gift.DiscountPrices)
                {
                    if (item.Bonus > request.Bonus)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "默认积分不能低于优惠价积分!"
                        };
                    }
                }

            }
            #endregion
            var giftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = gift.MallID ?? 0,
                OperatorID = CurrentUser?.UserId ?? 0,
                OperatorName = CurrentUser?.UserName ?? "",
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = gift.ID,
                GBonus = new ChangeModel { OriginValue = gift.Bonus.ToString("F0"), CurrentValue = request.Bonus.ToString("F0") }
            };
            gift = await giftInfoRepo.UpdateGiftBonus(request.ID, request.Bonus, updator: new UpdatorModel()
            {
                ID = giftInfoOpLog.OperatorID,
                Name = giftInfoOpLog.OperatorName
            });
            // 操作日志
            await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
            return new BaseResponse();
        }

        /// <summary>
        /// 变更金额
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateGiftMoney(UpdateGiftMoneyRequest request)
        {
            var gift = await giftInfoRepo.GetGiftInfo(request.ID, request.MallID);
            if (gift == null || gift.Status != GiftStatus.Freezed || gift.GiftType != GiftType.MallCooGift)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "礼品不存在或不可修改金额!"
                };
            }
            if (gift.IsOpenDiscount && gift.DiscountPrices != null && gift.DiscountPrices.Count > 0)
            {
                foreach (var item in gift.DiscountPrices)
                {
                    if (item.Price > request.Money)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "默认支付金额不能低于优惠价金额!"
                        };
                    }
                }

            }
            var giftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = gift.MallID ?? 0,
                OperatorID = CurrentUser?.UserId ?? 0,
                OperatorName = CurrentUser?.UserName ?? "",
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = gift.ID,
                GPrice = new ChangeModel { OriginValue = gift.PayMoney.ToString("F2"), CurrentValue = request.Money.ToString("F2") }
            };
            await giftInfoRepo.UpdateGiftPayMoney(gift.ID, request.Money, updator: new UpdatorModel()
            {
                ID = giftInfoOpLog.OperatorID,
                Name = giftInfoOpLog.OperatorName,
            });
            // 操作日志
            await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);

            return new BaseResponse();

        }

        /// <summary>
        /// 变更状态
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateStatus(UpdateStatusRequest request)
        {
            if (!request.Status.HasValue)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "无效的状态"
                };
            }
            var old = await giftInfoRepo.GetGiftInfo(request.ID, request.MallID);
            if (old==null) {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "未查询到礼品"
                };
            }
            if (old.Status == GiftStatus.Deleted)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "当前礼品已经删除，刷新列表重试"
                };
            }
            if (old.Status== request.Status) {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = $"当前选中的礼品{DataDict.OperateGiftStatusDict[old.Status]}，无需重复操作"
                };
            }
            if (old.VoucherCoupons != null && old.VoucherCoupons.Any(x => string.IsNullOrEmpty(x.CardVoucherRealID)))
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "礼品券投放失败,无法修改状态"
                };
            }
            // 删除退库存
            if (request.Status.Value == GiftStatus.Deleted && (!string.IsNullOrEmpty(old.CardVoucherRealID) || old.VoucherCoupons != null))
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
                    MallID = old.MallID ?? 0,
                    UserID = CurrentUser?.UserId ?? 0,
                    UserName = CurrentUser?.UserName ?? "",
                });
                if (voucherRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "删除失败,返还券库存,失败原因:" + voucherRes.Message
                    };
                }
            }
            var giftInfoOpLog = new GiftInfoOpLog()
            {
                MallID = request.MallID,
                OperatorID = CurrentUser?.UserId ?? 0,
                OperatorName = CurrentUser?.UserName ?? "",
                OperType = OperType.Update,
                OperatorTime = DateTime.Now,
                GID = request.ID,
                GStatus = new ChangeModel { OriginValue = DataDict.GiftStatusDict[old.Status], CurrentValue = DataDict.GiftStatusDict[request.Status.Value] }
            };
            await UpdateGiftStatus(request.ID, request.Status.Value, old, new UpdatorModel()
            {
                ID = giftInfoOpLog.OperatorID,
                Name = giftInfoOpLog.OperatorName,
            });

            // 操作日志
            await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
            return new BaseResponse();
        }
        /// <summary>
        /// 更新礼品状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateGiftStatus(long ID, GiftStatus status, GiftInfo old, UpdatorModel updator = null)
        {
            if (status == GiftStatus.Normal && old.LimitStockType != LimitStockType.None)
            {
                old.LimitStockCount = old.LimitCount - (await GetLimitStockCount(old.ID, old.LimitStockType));
                old.LimitStockCount = old.LimitStockCount < 0 ? 0 : old.LimitStockCount;
            }
            await giftInfoRepo.UpdateGiftStatus(ID, status, old, updator);
        }

        /// <summary>
        /// 获取限制库存
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetLimitStockCount(long id, LimitStockType limitStockType)
        {
            if (limitStockType == LimitStockType.None)
            {
                return 0;
            }
            var time = GiftUtil.GenerateDateTime(limitStockType);
            var count = await giftOrderRepo.GetLimitCount(id, time);
            return (int)count;
        }
        #region 库存提醒相关
        /// <summary>
        /// 库存提醒
        /// </summary>
        /// <param name="gift"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DoGiftStockNotice(GiftInfo gift)
        {
            // 配置
            var giftConfig = await mallGiftConfigRepo.GetMallGiftConfig(gift.MallID ?? 0);
            if (giftConfig?.IsArrivalNotice ?? false)
            {
                var noticeList = await giftStockNoticeRepo.GetListAsync(e => e.MallID == (gift.MallID ?? 0) && e.GiftID == gift.ID
                   && e.ArrivalNoticeStatus == Enum.ArrivalNoticeStatus.UnNotice);
                if (noticeList.Count > 0)
                {
                    // 批量异步循环推送
                    foreach (var notice in noticeList)
                    {
                        try
                        {
                            _ = Task.Run(async () =>
                            await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(new MessageCenter2.Client.Std.contract.SendMessageRequest()
                            {
                                MallId = gift.MallID.Value,
                                Module = "gift_bonus",
                                Event = "arrival_notice",
                                UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                                {
                                    UserId = notice.UID
                                },
                                Order = new MessageCenter2.Client.Std.contract.OrderCollection()
                                {
                                    BusinessId = notice.ID + "_" + gift.MallID,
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
                        }
                        catch (Exception ex)
                        {

                            throw;
                        }
                    }
                    await UpdateNoticeStatusByIds(noticeList.Select(e => e.ID).ToList());
                }
            }
            return new Tuple<bool, string>(true, "");
        }

        /// <summary>
        /// 批量更新通知状态
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async Task UpdateNoticeStatusByIds(List<long> list)
        {
            var updator = Builders<GiftStockNotice>.Update.Set(e => e.ArrivalNoticeStatus, Enum.ArrivalNoticeStatus.Noticed);
            await giftStockNoticeRepo.UpdateManyAsync(GiftStockNoticeRepo.Filter.Where(e => list.Contains(e.ID)), updator);
        }
        #endregion
        /// <summary>
        /// 获取礼品详情(用户编辑)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<GiftInfoModel>> GetGiftInfo(GiftInfoRequest request)
        {
            GiftInfo gift = new GiftInfo();
            // 配置
            var giftConfig = await mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (giftConfig == null)
            {
                giftConfig = new MallGiftConfig();
            }
            if (request.ID > 0)
            {
                gift = await giftInfoRepo.GetGiftInfo(request.ID, request.MallID);
                if (gift == null)
                {
                    return new BaseResponse<GiftInfoModel>()
                    {
                        Code = 0,
                        Message = "获取礼品信息失败"
                    };
                }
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
                            if (gift.VoucherCoupon != null)
                            {
                                gift.VoucherCoupon.YXQ = e.ExpDate;
                                gift.VoucherCoupon.Name = e.Name;
                            }
                            else
                            {
                                var coupon = gift.VoucherCoupons.FirstOrDefault(f => e.RuleNo == f.RuleNo);
                                if (coupon != null)
                                {
                                    coupon.YXQ = e.ExpDate;
                                    if (e.ShopListDic != null)
                                    {
                                        coupon.JoinShopStr = String.Join("、", e.ShopListDic.Select(y => y.Value).ToList());
                                    }
                                    coupon.Name = e.Name;
                                    coupon.Verification = e.Verification == VerificationType.ShopVerification ? "商家" : "商场";
                                }
                            }
                        }
                    });
                    // 更新券信息
                    await UpdateGiftVoucherCoupon(gift);
                }


                if (gift.GiftType == GiftType.CRMGift)
                {
                    gift.ThirdStockCount = GetGiftStock(gift.MallID.Value, gift.ItemNo);
                }
                if (request.IsCopy)// 礼品复制
                {
                    gift.ID = 0;
                    gift.Status = GiftStatus.Freezed;
                    gift.VoucherCoupon = null;
                    gift.VoucherCoupons = null;
                    gift.CardVoucherRealID = "";
                    gift.CardVoucherRuleID = 0;
                    gift.DiscountCoreConfigInfoID = "";
                    gift.DiscountCoreId = "";
                    realSingleExCount = giftConfig?.SigleExchangeMaxCount ?? 0;
                }
                if (realSingleExCount > (giftConfig?.SigleExchangeMaxCount ?? 0))
                {
                    realSingleExCount = giftConfig?.SigleExchangeMaxCount ?? 0;
                }
                if (gift.ExpressType == ExpressType.Express)
                {
                    realSingleExCount = (giftConfig?.SigleExchangeMaxCount ?? 0);
                }
                var result = ObjectMapperManager.DefaultInstance.GetMapper<GiftInfo, GiftInfoModel>().Map(gift);
                result.SingleExCount = realSingleExCount;
                return new BaseResponse<GiftInfoModel>()
                {
                    Data = result
                };
            }
            else
            {
                if (request.PayType == GiftPayType.MixedPayment && giftConfig.PayType != GiftPayType.MixedPayment)
                {
                    return new BaseResponse<GiftInfoModel>()
                    {
                        Code = 0,
                        Message = "该商场不支持混合支付"
                    };
                }
                if (request.ExpressType == ExpressType.Express && !giftConfig.IsSupportExpress)
                {
                    return new BaseResponse<GiftInfoModel>()
                    {
                        Code = 0,
                        Message = "该商场不支持快递"
                    };
                }
                gift.PayType = request.PayType;
                gift.ExpressType = request.ExpressType;
                gift.MallID = request.MallID;
                gift.ExchangeDesc = giftConfig == null ? "" : giftConfig.ExchangeNotes;
                gift.IsMPGift = false;
                var result = ObjectMapperManager.DefaultInstance.GetMapper<GiftInfo, GiftInfoModel>().Map(gift);
                result.SingleExCount = giftConfig?.SigleExchangeMaxCount ?? 0;
                return new BaseResponse<GiftInfoModel>()
                {
                    Data = result
                };
            }
        }
        #region 查询实时礼品库存
        /// <summary>
        /// 查询实时礼品库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="giftItemNo"></param>
        /// <returns></returns>
        private int GetGiftStock(long mallID, string giftItemNo)
        {
            var ret = MallCardHelper.MallCardOutSideHelper.QueryGiftQoh(mallID, giftItemNo);
            if (ret.m == 1)
            {
                return ret.d;
            }
            return 0;
        }
        #endregion

        #region 创建礼品
        /// <summary>
        /// 创建礼品
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="giftItemNo"></param>
        /// <param name="giftName"></param>
        /// <param name="giftType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="content"></param>
        /// <param name="desc"></param>
        /// <param name="giftStock"></param>
        /// <param name="countLimit"></param>
        /// <param name="parkInTimes"></param>
        /// <param name="onePersonCanParkInTimes"></param>
        /// <param name="bonus"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        private bool CreateGift(long mallID, string giftItemNo, string giftName, string giftType, string startTime, string endTime, string content, string desc, int giftStock, int countLimit, int parkInTimes, int onePersonCanParkInTimes, double bonus, out string err)
        {
            err = "";
            var param = new List<string> {
                startTime,
                endTime,
                content,
                desc,
                giftStock.ToString(),
                parkInTimes.ToString(),
                onePersonCanParkInTimes.ToString(),
                onePersonCanParkInTimes.ToString(),
                "0",
                bonus.ToString(),
                "999999",
                giftItemNo,
                giftName,
                giftType,
                bonus.ToString(),
                giftStock.ToString(),
                "0",
                content,
                $"{giftItemNo}1"
            };

            var ret = MallCardHelper.MallCardOutSideHelper.AnyMallCard(mallID, "SyncCampaignGift", param);
            if (ret.m == 1)
            {
                return true;
            }
            else
            {
                err = ret._e;
            }
            return false;
        }
        #endregion
        /// <summary>
        /// 更新礼品券日期
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateGiftVoucherCoupon(GiftInfo gift)
        {
            await giftInfoRepo.FindOneAndUpdateAsync(e => e.ID == gift.ID, Builders<GiftInfo>.Update.Set(e => e.VoucherCoupon, gift.VoucherCoupon)
                .Set(e => e.VoucherCoupons, gift.VoucherCoupons));
        }
        /// <summary>
        /// 查询礼品编辑记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<List<GiftInfoOpLogModel>>> GetGiftInfoOpLogList(BaseIDRequest request)
        {
            var list = await giftInfoOpLogRepo.GetList(request.MallID, request.ID);
            return new BaseResponse<List<GiftInfoOpLogModel>>
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfoOpLog>, List<GiftInfoOpLogModel>>().Map(list)
            };
        }

        public async Task<BaseResponse> UpdateGift(UpdateGiftRequest request)
        {
            if (!request.IsRefund)
            {
                request.RefundInfo = null;
            }
            if (!request.IsMPGift) {
                request.IsMPGiftUseNow = false;
                request.IsOnlyMPGift = false;
            }
            if (request.ExpressType == ExpressType.SelfPickUp)
            {
                return await SaveGift(request);
            }
            else if (request.ExpressType == ExpressType.Express)
            {
                return await SaveGift_E(request);
            }
            else
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
        }
        /// <summary>
        /// 礼品保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        public async Task<BaseResponse> SaveGift(UpdateGiftRequest request)
        {
            try
            {
                //var HasPMS_GiftDiscountPrice = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.GiftDiscountPrice);
                GiftInfo model = null;
                try
                {
                    model = ObjectMapperManager.DefaultInstance.GetMapper<UpdateGiftRequest, GiftInfo>().Map(request);
                    if (!model.IsRefund)
                    {
                        model.RefundInfo = null;
                    }
                    if (model.IsRefund)
                    {
                        if (model.RefundInfo == null || (!model.RefundInfo.IsExpireAutoRefund && !model.RefundInfo.IsAnyTimeRefund))
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "开启支持退款，随意退和过期自动退必须选择一个"
                            };
                        }
                    }
                }
                catch (Exception)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }

                //if (!CheckMallPermission(model.MallID))
                //{
                //    return Json(new { success = false, message = "您无权限操作该商场" });
                //}
                var checkImageRes = checkImage(model);
                if (!checkImageRes.Item1)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = checkImageRes.Item2
                    };
                }

                var giftInfoOpLog = new GiftInfoOpLog() { MallID = model.MallID.Value, OperatorID = CurrentUser.UserId, OperatorName = CurrentUser.UserName };
                if (!model.IsShowTakePlace)
                {
                    model.TakePlace = "";
                    model.IsNeedConfirmTakePlace = false;
                }
                if (model.ID > 0)
                {
                    var gift = await giftInfoRepo.GetGiftInfo(model.ID);
                    if (gift == null)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "参数错误，不存在该数据"
                        };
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
                    var config = await mallGiftConfigRepo.GetMallGiftConfig(gift.MallID.Value);
                    if (config != null && config.IsCaptcha)
                    {
                        gift.IsCaptcha = model.IsCaptcha;
                    }

                    // 礼品名称
                    gift.Name = model.Name;
                    // 三方礼品库存
                    if (gift.GiftType == GiftType.CRMGift)
                    {
                        gift.ThirdStockCount = GetGiftStock(gift.MallID.Value, gift.ItemNo);
                    }
                    // 礼品图片
                    //gift.Photo = model.Photo;
                    gift.Photo = model.Photos.FirstOrDefault();
                    gift.Photos = model.Photos;
                    // 礼品说明
                    gift.Content = model.Content;
                    gift.IsHaveThumbnail = model.IsHaveThumbnail;
                    gift.Thumbnail = model.Thumbnail;
                    gift.OrderRank = model.OrderRank;
                    gift.MaxChangeCount = model.MaxChangeCount;
                    gift.UpdatorID = CurrentUser.UserId;
                    gift.Updator = CurrentUser.UserName;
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
                    gift.IsMPGiftUseNow = model.IsMPGift ? model.IsMPGiftUseNow : false;
                    gift.IsOnlyMPGift = model.IsMPGift ? model.IsOnlyMPGift : false;
                    gift.MPPrice = model.IsMPGift ? model.MPPrice : 0;
                    gift.ExchangeDesc = model.ExchangeDesc;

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
                        if (!CreateGift(gift.MallID.Value, gift.ItemNo, gift.Name, "卡券礼品", gift.OnlineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), gift.OfflineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), gift.Content, gift.Content, gift.StockCount, gift.StockCount, 0, gift.MaxChangeCount, gift.Bonus, out err))
                        {
                            model.Status = GiftStatus.Freezed;
                            await giftInfoRepo.EditGiftInfo(gift.ID, gift);
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "同步礼品异常," + err
                            };
                        }
                    }
                    if (!gift.IsHaveThumbnail)
                    {
                        gift.Thumbnail = "";
                    }
                    gift.ShareContent = model.ShareContent;
                    gift.IsShare = model.IsShare;
                    gift.IsRefund = model.IsRefund;
                    gift.RefundInfo = model.RefundInfo;
                    gift.Labels = model.Labels;
                    gift.ExchangeMethod = model.ExchangeMethod;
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
                        gift.LimitStockType = model.LimitStockType;
                        gift.LimitCount = model.LimitCount;
                        if (gift.LimitStockType != LimitStockType.None)
                        {
                            gift.LimitStockCount = gift.LimitCount - (await GetLimitStockCount(gift.ID, gift.LimitStockType));
                            gift.LimitStockCount = gift.LimitStockCount < 0 ? 0 : gift.LimitStockCount;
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
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改金额!"
                            };
                        }
                        if (model.Bonus != gift.Bonus)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改积分!"
                            };
                        }
                        if (gift.IsNeedCard != model.IsNeedCard)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改会员专享!"
                            };
                        }
                        if (gift.DiscountPrices != null && model.DiscountPrices != null)
                        {
                            foreach (var item in model.DiscountPrices)
                            {
                                var itemPrices = gift.DiscountPrices.Where(x => x.DiscountID == item.DiscountID).FirstOrDefault();
                                if (itemPrices == null)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                                    };
                                }
                                else if (itemPrices.Bonus != item.Bonus)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                                    };
                                }
                                else if (itemPrices.Price != item.Price)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                                    };
                                }
                            }
                        }
                        else if (gift.DiscountPrices == null && model.DiscountPrices == null)
                        {
                        }
                        else
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                            };
                        }
                        if (model.IsDiscountUpdate == 1 && !string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.DiscountCoreConfigInfoID != gift.DiscountCoreConfigInfoID)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改兑换权益限制!"
                            };
                        }
                        if (gift.LimitStockType != model.LimitStockType || gift.LimitCount != gift.LimitCount)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改库存限制!"
                            };
                        }
                    }
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.IsDiscountUpdate == 1)
                    {
                        try
                        {
                            gift.DiscountCoreConfigInfoID = model.DiscountCoreConfigInfoID;
                            var setInfoRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountSetInfo(new BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                return new BaseResponse()
                                {
                                    Code = 0,
                                    Message = "保存失败,请重新设置兑换权益限制！" + setInfoRes.Message
                                };
                            }
                            else
                            {
                                gift.DiscountCoreId = setInfoRes.Data;
                            }
                        }
                        catch (Exception ex)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "保存失败,请重新设置兑换权益限制！",
                                Err = ex.Message
                            };
                        }

                    }
                    await ChangeCardTypeName(gift.MallCardTypeList, gift.DiscountPrices, gift.MallID ?? 0);
                    await giftInfoRepo.EditGiftInfo(gift.ID, gift);
                    giftInfoOpLog.OperType = OperType.Update;
                }
                else
                {
                    if (model.PayType == GiftPayType.MixedPayment && model.Bonus < 0)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "混合支付积分必须大于等于0!"
                        };
                    }
                    var checkRes = CheckGiftInfo(model);
                    if (!checkRes.Item1)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = checkRes.Item2
                        };
                    }
                    var mall = GetMall(model.MallID.Value);
                    model.MallName = mall.Name;
                    model.Creator = CurrentUser.UserName;
                    model.CreatorID = CurrentUser.UserId;
                    model.CreateTime = DateTime.Now;
                    model.Status = GiftStatus.Freezed;
                    model.IsOld = 1;
                    model.FirstOnlineTime = null;
                    if (!model.IsHaveThumbnail)
                    {
                        model.Thumbnail = "";
                    }
                    model.Photo = model.Photos.FirstOrDefault();
                    model.CouponCount = model.StockCount;// 投放券数量
                    // 等级优惠ID
                    if (model.DiscountPrices != null)
                    {
                        model.DiscountPrices.ForEach(e =>
                        {
                            e.DiscountID = Mc.Util.GUDIHelper.GetBy32();
                        });
                    }
                    await giftInfoRepo.Add(model);
                    // 同步礼品
                    if (model.GiftType == Enum.GiftType.SyncGift)
                    {
                        string err = "";
                        model.ItemNo = "SWG" + model.ID.ToString();
                        model.Remark = $"{model.ItemNo}1";
                        if (CreateGift(model.MallID.Value, model.ItemNo, model.Name, "卡券礼品", model.OnlineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), model.OfflineTime.Value.ToString("MM/dd/yyyy HH:mm:ss"), model.Content, model.Content, model.StockCount, model.StockCount, 0, model.MaxChangeCount, model.Bonus, out err))
                        {
                            await giftInfoRepo.EditGiftInfo(model.ID, model);
                        }
                        else
                        {
                            model.Status = GiftStatus.Deleted;
                            await giftInfoRepo.EditGiftInfo(model.ID, model);
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "同步礼品异常"
                            };
                        }
                    }
                    //如果有配置权益，需要设置规则信息
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID))
                    {
                        try
                        {
                            var setInfoRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountSetInfo(new BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                model.Status = GiftStatus.Deleted;
                                await giftInfoRepo.EditGiftInfo(model.ID, model);
                                return new BaseResponse()
                                {
                                    Code = 0,
                                    Message = "保存失败,请重新设置兑换权益限制！",
                                    Err = setInfoRes.Message
                                };
                            }
                            else
                            {
                                model.DiscountCoreId = setInfoRes.Data;
                                await giftInfoRepo.EditGiftInfo(model.ID, model);
                            }
                        }
                        catch (Exception ex)
                        {

                            model.Status = GiftStatus.Deleted;
                            await giftInfoRepo.EditGiftInfo(model.ID, model);
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = ex.Message,
                            };
                        }

                    }
                    if (model.CRMGiftNoCoupon == 0)
                    {
                        var putInCoupons = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                        foreach (var coupon in model.VoucherCoupons)
                        {
                            coupon.LockCount = coupon.Count * model.StockCount;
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
                                ThirdPartyItemID = coupon.ID + model.ItemNo,
                                ThirdPartyName = model.Name,
                                Type = Mc.CouponCenter.Enum.CardVoucherType.ExchangeVoucher,
                            });
                        }

                        // 初始化投放券
                        var CardVoucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                        {
                            AddPutInCoupon = putInCoupons,
                            MallID = model.MallID.Value,
                            UserID = CurrentUser.UserId,
                            UserName = CurrentUser.UserName,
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
                        await giftInfoRepo.EditGiftInfo(model.ID, model);
                        if (model.Status == GiftStatus.Deleted)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "保存失败,请重新设置兑换券！"
                            };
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
                }
                giftInfoOpLog.OperatorTime = DateTime.Now;
                await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
                return new BaseResponse() { RetID = model.ID };
            }
            catch (Exception ex)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }


        public async Task<BaseResponse> SaveGift_E(UpdateGiftRequest request)
        {
            try
            {
                // var HasPMS_GiftDiscountPrice = Mc.Gift.MP.WebSite.Util.CheckLoginUtil.IsHasPermission(Mc.Gift.MP.WebSite.Util.PermissionList.GiftDiscountPrice);
                GiftInfo model = null;
                try
                {
                    model = ObjectMapperManager.DefaultInstance.GetMapper<UpdateGiftRequest, GiftInfo>().Map(request);
                    if (!model.IsRefund)
                    {
                        model.RefundInfo = null;
                    }
                    if (model.RefundInfo != null)
                    {
                        model.RefundInfo.IsExpireAutoRefund = false;
                    }
                    if (model.IsRefund)
                    {
                        if (model.RefundInfo == null ||  !model.RefundInfo.IsAnyTimeRefund)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "开启支持退款，随意退必须选择"
                            };
                        }
                    }
                }
                catch (Exception)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
                //if (!CheckMallPermission(model.MallID))
                //{
                //    return Json(new { success = false, message = "您无权限操作该商场" });
                //}

                var checkImageRes = checkImage(model);
                if (!checkImageRes.Item1)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = checkImageRes.Item2
                    };
                }

                var giftInfoOpLog = new GiftInfoOpLog() { MallID = model.MallID.Value, OperatorID = CurrentUser.UserId, OperatorName = CurrentUser.UserName };
                if (!model.IsShowTakePlace)
                {
                    model.TakePlace = "";
                }
                if (model.ID > 0)
                {
                    var gift = await giftInfoRepo.GetGiftInfo(model.ID);
                    if (gift == null)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "参数错误，不存在该数据"
                        };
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
                    var config = await mallGiftConfigRepo.GetMallGiftConfig(gift.MallID.Value);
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
                    gift.Content = model.Content;
                    gift.IsHaveThumbnail = model.IsHaveThumbnail;
                    gift.Thumbnail = model.Thumbnail;
                    gift.OrderRank = model.OrderRank;
                    gift.MaxChangeCount = model.MaxChangeCount;
                    gift.UpdatorID = CurrentUser.UserId;
                    gift.Updator = CurrentUser.UserName;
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
                    gift.ExchangeDesc = model.ExchangeDesc;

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
                    gift.ExchangeMethod = model.ExchangeMethod;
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
                        gift.LimitStockType = model.LimitStockType;
                        gift.LimitCount = model.LimitCount;
                        if (gift.LimitStockType != LimitStockType.None)
                        {
                            gift.LimitStockCount = gift.LimitCount - (await GetLimitStockCount(gift.ID, gift.LimitStockType));
                            gift.LimitStockCount = gift.LimitStockCount < 0 ? 0 : gift.LimitStockCount;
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
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改金额!"
                            };
                        }
                        if (model.Bonus != gift.Bonus)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改积分!"
                            };
                        }
                        if (gift.DiscountPrices != null && model.DiscountPrices != null)
                        {
                            foreach (var item in model.DiscountPrices)
                            {
                                var itemPrices = gift.DiscountPrices.Where(x => x.DiscountID == item.DiscountID).FirstOrDefault();
                                if (itemPrices == null)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                                    };
                                }
                                else if (itemPrices.Bonus != item.Bonus)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                                    };
                                }
                                else if (itemPrices.Price != item.Price)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                                    };
                                }
                            }
                        }
                        else if (gift.DiscountPrices == null && model.DiscountPrices == null)
                        {
                        }
                        else
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改会员优惠价!"
                            };
                        }
                        if (model.IsDiscountUpdate == 1 && !string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.DiscountCoreConfigInfoID != gift.DiscountCoreConfigInfoID)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改兑换权益限制!"
                            };
                        }
                        if (gift.LimitStockType != model.LimitStockType || gift.LimitCount != gift.LimitCount)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "该礼品状态不是冻结中，不能更改库存限制!"
                            };
                        }
                    }
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID) && model.IsDiscountUpdate == 1)
                    {
                        try
                        {
                            gift.DiscountCoreConfigInfoID = model.DiscountCoreConfigInfoID;
                            var setInfoRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountSetInfo(new BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                return new BaseResponse()
                                {
                                    Code = 0,
                                    Message = "保存失败,请重新设置兑换权益限制！",
                                    Err = setInfoRes.Message
                                };
                            }
                            else
                            {
                                gift.DiscountCoreId = setInfoRes.Data;
                            }
                        }
                        catch (Exception ex)
                        {
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = "保存失败,请重新设置兑换权益限制！",
                                Err = ex.Message
                            };
                        }

                    }
                    await ChangeCardTypeName(gift.MallCardTypeList, gift.DiscountPrices, gift.MallID ?? 0);
                    await giftInfoRepo.EditGiftInfo(gift.ID, gift);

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
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = checkRes.Item2,
                        };
                    }
                    var mall = GetMall(model.MallID.Value);
                    model.MallName = mall.Name;
                    model.Creator = CurrentUser.UserName;
                    model.CreatorID = CurrentUser.UserId;
                    model.CreateTime = DateTime.Now;
                    model.Status = GiftStatus.Freezed;
                    model.IsOld = 1;
                    model.FirstOnlineTime = null;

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
                    await giftInfoRepo.Add(model);
                    //如果有配置权益，需要设置规则信息
                    if (!string.IsNullOrEmpty(model.DiscountCoreConfigInfoID))
                    {
                        try
                        {
                            var setInfoRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountSetInfo(new BaseConfigInfoRequest()
                            {
                                MallID = model.MallID.Value,
                                BaseConfigInfoID = model.DiscountCoreConfigInfoID,
                                BusinessID = model.ID.ToString(),
                            });
                            if (setInfoRes.Code != 1 || string.IsNullOrEmpty(setInfoRes.Data))
                            { //失败
                                model.Status = GiftStatus.Deleted;
                                await giftInfoRepo.EditGiftInfo(model.ID, model);
                                if (model.Status == GiftStatus.Deleted)
                                {
                                    return new BaseResponse()
                                    {
                                        Code = 0,
                                        Message = "保存失败,请重新设置兑换权益限制！"
                                    };
                                }
                            }
                            else
                            {
                                model.DiscountCoreId = setInfoRes.Data;
                                await giftInfoRepo.EditGiftInfo(model.ID, model);
                            }
                        }
                        catch (Exception ex)
                        {

                            model.Status = GiftStatus.Deleted;
                            await giftInfoRepo.EditGiftInfo(model.ID, model);
                            return new BaseResponse()
                            {
                                Code = 0,
                                Message = ex.Message
                            };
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
                }
                giftInfoOpLog.OperatorTime = DateTime.Now;
                await giftInfoOpLogRepo.InsertAsync(giftInfoOpLog);
                return new BaseResponse() { RetID = model.ID};
            }
            catch (Exception ex)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        private MallCModel GetMall(long mallID)
        {
            var mallRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMall(new ClientUser.Service.ContractModel.MallGetRequest
            {
                ID = mallID
            });
            return mallRes.Data;
        }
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
            if (gift.StockCount <= 0)
            {
                return new Tuple<bool, string>(false, "请输入礼品库存！");
            }
            if (gift.Photos == null || gift.Photos.Count <= 0)
            {
                return new Tuple<bool, string>(false, "请上传礼品图片！");
            }
            if (gift.IsHaveThumbnail)
            {
                if (string.IsNullOrEmpty(gift.Thumbnail))
                {
                    return new Tuple<bool, string>(false, "请上传列表图片！");
                }
            }
            if (gift.IsShowTakePlace)
            {
                if (string.IsNullOrEmpty(gift.TakePlace))
                {
                    return new Tuple<bool, string>(false, "请输入领取/兑换地点！");
                }
            }
            if (gift.ExpressType == ExpressType.SelfPickUp)
            { //自提验证券
                if (gift.VoucherCoupons == null || gift.VoucherCoupons.Count <= 0)
                {
                    return new Tuple<bool, string>(false, "请选择投放的券！");
                }
                if (gift.VoucherCoupons.Exists(item => item.PlatformType == CouponPlatformType.MallcooCoupon && item.Count > 20))
                {
                    return new Tuple<bool, string>(false, "猫酷券单种券上限为20！");
                }
                if (gift.VoucherCoupons.Exists(item => item.PlatformType != CouponPlatformType.MallcooCoupon && item.Count > 1))
                {
                    return new Tuple<bool, string>(false, "第三方券单种券上限为1！");
                }
                if (gift.VoucherCoupons.Exists(item => item.PlatformType != CouponPlatformType.MallcooCoupon && item.PlatformType != CouponPlatformType.WuShangCoupon) && gift.VoucherCoupons.Count > 1)
                {
                    return new Tuple<bool, string>(false, "第三方券只能添加1种且不能与猫酷券组合投放！");
                }
                if (gift.VoucherCoupons.Sum(item => item.Count) > 100)
                {
                    return new Tuple<bool, string>(false, "用户单次能兑换券的数量最多为100张!！");
                }
                foreach (var item in gift.VoucherCoupons)
                {
                    item.LockCount = item.Count * gift.StockCount;
                }
            }
            if (!gift.OnlineTime.HasValue)
            {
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
            if (gift.IsNeedCard.HasValue && gift.IsNeedCard.Value)
            {
                if (gift.MallCardTypeList == null || gift.MallCardTypeList.Count <= 0)
                {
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

            if ((gift.ExpressType == ExpressType.Express || gift.PayType == GiftPayType.MixedPayment) && gift.IsMPGift)
            {
                return new Tuple<bool, string>(false, "快递或者混合支付的礼品不支持客服台兑换！");
            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region 验证图片地址
        /// <summary>
        /// 验证图片地址
        /// </summary>
        /// <returns></returns>
        public Tuple<bool, string> checkImage(GiftInfo gift)
        {
            if (!string.IsNullOrEmpty(gift.Thumbnail))
            {
                if (gift.Thumbnail.Equals("sp_mall/undefined"))
                {
                    return new Tuple<bool, string>(false, "列表图片地址错误，请删除成功上传");
                }
            }
            if (gift.ShareContent != null && !string.IsNullOrEmpty(gift.ShareContent.Photo))
            {
                if (gift.ShareContent.Photo.Equals("sp_mall/undefined"))
                {
                    return new Tuple<bool, string>(false, "分享信息图片地址错误，请删除成功上传");
                }
            }
            if (gift.Photos != null && gift.Photos.Count > 0)
            {
                for (int i = 0; i < gift.Photos.Count; i++)
                {
                    var photo = gift.Photos[i];
                    if (photo.Equals("sp_mall/undefined"))
                    {
                        return new Tuple<bool, string>(false, $"第{i + 1}张礼品图片地址错误，请删除成功上传");
                    }
                }
            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region  获取第三方礼品
        /// <summary>
        /// 获取第三方礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<object>> GetThirdGiftList(ThirdGiftListRequest request)
        {
            List<object> dataList = new List<object>();

            var ret = await Mc.MallCardHelper.MallCardOutSideHelper.QueryGiftListAsync(new MVip.Contract.Param.GetGiftListParam()
            {
                MallID = request.MallID
            });
            List<Mc.MVip.Contract.Model.GiftDetailModel> list = new List<Mc.MVip.Contract.Model.GiftDetailModel>();
            if (ret.Code == 1)
            {
                var giftDetails = ret.Data;
                if (giftDetails != null && giftDetails.Count >= 0 && !string.IsNullOrEmpty(request.Name))
                {
                    list = giftDetails.Details.Where(e => e.Name.Contains(request.Name)).Take(request.Limit).ToList();
                }
                else if (giftDetails != null)
                {
                    list = giftDetails.Details.Take(request.Limit).ToList();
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
            return new BaseResponse<object>()
            {
                Data = dataList
            };
        }
        #endregion

        #region 批量更新礼品状态
        public async Task<BaseResponse> BatchUpdateStatus(BatchUpdateStatusRequest request)
        {
            if (request.Status == null || (request.Status != GiftStatus.Normal && request.Status != GiftStatus.Freezed))
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            List<string> message =new List<string>();
            if (request.Gifts==null|| request.Gifts.Count<=0) {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "请选择操作的礼品"
                };
            }
            foreach (var item in request.Gifts)
            {
                UpdateStatusRequest updateStatusRequest = new UpdateStatusRequest();
                updateStatusRequest.ID = item.ID;
                updateStatusRequest.Status = request.Status;
                updateStatusRequest.MallID = request.MallID;
                var result =await UpdateStatus(updateStatusRequest);
                if (result.Code!=1)
                {
                    message.Add($"{item.Name}:{result.Message}");
                }
            }
            if (message.Count <= 0) {
                return new BaseResponse()
                {
                    Code = 1,
                };
            }
            return new BaseResponse()
            {
                Code=0,
                Message=string.Join("<br><br>", message)
            };
        }

        #endregion

        #region

        /// <summary>
        /// 模糊查询礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<List<SelectGiftInfoModel>>> GetSelectGiftList(SelectGiftListRequest request)
        {
            var list = await giftInfoRepo.GetSelectList(request.MallID, request.Keyword,request.GiftId);
            return new BaseResponse<List<SelectGiftInfoModel>>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfo>, List<SelectGiftInfoModel>>().Map(list),
            };
        }
        #endregion
    }
}
