using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Code;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.BFC;
using Mc.Custom.Entity.BFC;
using Mc.Custom.BaseRepository.Mongo;
using MongoDB.Repository;
using Mc.Custom.Entity.Coupons.Package;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponPackage;
using Mc.Custom.Enum.Coupons;
using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Client;
using Mc.Custom.Entity.ShoppingMall;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.CouponCenter.Enum;
using System.Configuration;
using System.Collections.Concurrent;

namespace Mc.Custom.ClientApp.Service
{
    public class CouponPackageService
    {
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private static MLong_CustomRepostory<CouponPackageRule> couponPackageRuleRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<CouponPackageRule>>();
        private static MLong_CustomRepostory<CouponPackageOrder> couponPackageOrderRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<CouponPackageOrder>>();
        private static BuyStatisticsRepo buyStatisticsRepo => RepositoryContainer.Resolve<BuyStatisticsRepo>();
        private static MLong_CustomRepostory<OrderLog> orderLogRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<OrderLog>>();
        private static readonly string LockStockRedisKey = "CouponPackage:Buy_{0}_{1}";
        /// <summary>
        /// 订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<BuyCouponPackageOrderModel>>> GetOrderList(PageRequestModel request, long uID)
        {
            var orderList = await couponPackageOrderRepo.GetListAsync(MLong_CustomRepostory<CouponPackageOrder>.Filter.Where(e => e.UserId == uID),
                    sort: MLong_CustomRepostory<CouponPackageOrder>.Sort.Descending(e => e.CreateTime),
                    limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var ret = orderList.Select(e => new BuyCouponPackageOrderModel
            {
                Amount = e.Amount > 1 ? e.Amount.ToString("#.##") : e.Amount.ToString("0.##"),
                CreateTime = e.CreateTime,
                OrderID = e.ID,
                OrderNo = e.OrderNo,
                PayOrderID = e.PayOrderID,
                PayOrderStatus = e.PayOrderStatus,
                Photo = e.Photo,
                RuleName = e.RuleName,
                ExpiredTime = e.ExpiredTime,
                CurrentTime = DateTime.Now,
                PayUrl = Mallcoo_SiteDomain + "a/pay/" + e.MallID + "/pay/payorder?id=" + e.PayOrderID
            }).ToList();
            return new ResponseModel<List<BuyCouponPackageOrderModel>>
            {
                Data = ret
            };
        }

        /// <summary>
        /// 券详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<PackageOrderModel>> OrderDetail(OrderDetailRequest request, long uID)
        {
            var order = await couponPackageOrderRepo.GetAsync(e => e.ID == request.ID && e.UserId == uID);
            if (order == null)
            {
                return new ResponseModel<PackageOrderModel>
                {
                    Code = 0,
                    Message = "订单不存在"
                };
            }
            
            var orderModel = new PackageOrderModel
            {
                Name = order.RuleName,
                BussinessID = order.OrderNo
            };
            //var orderCoupons = new List<OrderCouponModel>();
            //order.SendCoupons.ForEach(e =>
            //{
            //    var orderCoupon = new OrderCouponModel
            //    {
            //        Name = e.PackageName
            //    };
            //    orderCoupon.CouponDetails = e.SendCouponDetails.Where(f => f.Status == SendCouponStatus.Success).Select(f => new OrderCouponDetailModel
            //    {
            //        Count = f.Count,
            //        BussinessID = order.OrderNo
            //    }).ToList();
            //    orderCoupons.Add(orderCoupon);
            //});
            //orderModel.OrderCoupons = orderCoupons;
            return new ResponseModel<PackageOrderModel>
            {
                Data = orderModel
            };
        }

        /// <summary>
        /// 订单过期
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> PackageOrderExpired(BaseRequest request)
        {
            var orderList = await couponPackageOrderRepo.GetListAsync(MLong_CustomRepostory <CouponPackageOrder>.Filter.Where(e => e.ExpiredTime > DateTime.Now.AddDays(-5)
                && e.ExpiredTime <= DateTime.Now && e.PayOrderStatus == PayOrderStatus.WaitPay) , 
                    sort: MLong_CustomRepostory<CouponPackageOrder>.Sort.Ascending(e => e.ExpiredTime), limit:10);
            // 过期
            if(orderList.Count>0)
            {
                new Task(async () =>
                {
                    foreach (var order in orderList)
                    {
                        await CancelOrder(new CancelOrderRequest { 
                            ID = order.ID,
                        },order.UserId, "订单超时取消");
                    }
                }).Start();
            }
            return new ResponseModel { };
        }

        /// <summary>
        /// 重新发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ReSendCoupon(OrderDetailRequest request)
        {
            var order = await couponPackageOrderRepo.GetAsync(e => e.ID == request.ID && e.MallID == request.Mallid);
            if(order.PayOrderStatus!= PayOrderStatus.Payed)
            {
                return new ResponseModel { 
                    Code = 0,
                    Message = "订单未支付成功,不能发券"
                };
            }
            if (order.SendCouponStatus == SendCouponStatus.Success)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "订单已发券成功"
                };
            }
            var result = await SendCoupon(order);
            return new ResponseModel
            {
                Code = result ? 1 : 0,
                Message = result ? "" : "发券失败,请重试"
            };
        }

        private static string Mallcoo_SiteDomain = ConfigurationManager.AppSettings["Mallcoo_SiteDomain"];


        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CancelOrder(CancelOrderRequest request, long uID,string msg = "订单取消")
        {
            var order = await couponPackageOrderRepo.GetAsync(e => e.ID == request.ID && e.UserId == uID);
            if(order.PayOrderStatus == PayOrderStatus.Cencel)
            {
                return new ResponseModel{ Message = "订单已取消" };
            }
            if (order.PayOrderStatus != PayOrderStatus.WaitPay)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "只有待支付的订单才能取消"
                };
            }
            order = await couponPackageOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID && e.PayOrderStatus == PayOrderStatus.WaitPay,
                MLong_CustomRepostory<CouponPackageOrder>.Update.Set(e => e.PayOrderStatus, PayOrderStatus.Cencel));
            if (order == null)
                return new ResponseModel
                {
                    Code = 0,
                    Message = "只有待支付的订单才能取消"
                };
            // 退库存
            var packageRule = await couponPackageRuleRepo.GetAsync(e => e.ID == order.RuleID);
            // 还原库存
            var result = await LockStock(packageRule.MallID, packageRule.ID, async () =>
            {
                return await CancelOrderStock(packageRule, order);
            });
            if (!string.IsNullOrEmpty(result.Item1))
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = result.Item1
                };
            }
            await AddOrderLog(order, $"{msg}--->还原大礼包库存");
            return new ResponseModel { };
        }

        /// <summary>
        /// 还原库存
        /// </summary>
        /// <param name="packageRule"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task<Tuple<string, CouponPackageOrder>> CancelOrderStock(CouponPackageRule packageRule, CouponPackageOrder order)
        {
            var order_coupons_packages = order.SendCoupons;
            var rule_coupons_packages = packageRule.CouponPackages;
            Parallel.ForEach(rule_coupons_packages, (rule_coupons_package) =>
            {
                var order_coupons_package = order_coupons_packages.FirstOrDefault(e => e.PackageID == rule_coupons_package.PackageID);
                if (order_coupons_package != null)
                {
                    foreach (var order_coupon in order_coupons_package.SendCouponDetails)
                    {
                        var putin_coupon = rule_coupons_package.PutInCoupons.FirstOrDefault(e => e.ID == order_coupon.ID);
                        if (putin_coupon != null)
                        {
                            putin_coupon.StoreCount += order_coupon.Count;
                        }
                    }
                }
            });
            if (packageRule.LimitCount.HasValue)
            {
                // 限购还原
                await buyStatisticsRepo.ResetBuyStatisticsByUID(order.UserId, order.RuleID, 1);
            }

            await couponPackageRuleRepo.FindOneAndUpdateAsync(e => e.ID == packageRule.ID, MLong_CustomRepostory<CouponPackageRule>.Update
                .Inc(e => e.BuyCount, -1).Set(e => e.CouponPackages, packageRule.CouponPackages));
            return new Tuple<string, CouponPackageOrder>("", null);
        }

        private static async Task<Tuple<string, CouponPackageOrder>> LockStock(long mallid, long val, Func<Task<Tuple<string, CouponPackageOrder>>> func)
        {
            string redisKey = string.Format(LockStockRedisKey, mallid, val);
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, val, TimeSpan.FromSeconds(5));
            var startTime = DateTime.Now;
            while (!isLock)//未获取锁
            {
                isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, val, TimeSpan.FromSeconds(5));
                if (!isLock && DateTime.Now.Subtract(startTime).TotalSeconds > 3)
                    return new Tuple<string, CouponPackageOrder>("请求失败,请重试", null);
            }
            try
            {
                return await func();
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, val);
            }
        }


        /// <summary>
        /// 购买大礼包
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<BuyCouponPackageModel>> BuyCouponPackage(BuyCouponPackageRequest request, long uid)
        {
            // 用户信息校验
            var cardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest
            {
                MallID = request.Mallid,
                UID = uid
            });
            if (cardRes.Code != 1 || cardRes.Data == null || string.IsNullOrEmpty(cardRes.Data.CardNo))
            {
                
                return new ContractModel.ResponseModel<BuyCouponPackageModel>
                {
                    Code = 321,
                    Message = "本活动仅限制会员购买"
                };
            }
            
            var packageRule = await couponPackageRuleRepo.GetAsync(e =>
               !e.IsDel && e.Status == PackageStatus.OnLine && e.ID == request.ID && e.MallID == request.Mallid);
            #region 1.基础校验
            if (packageRule == null)
            {
                return new ContractModel.ResponseModel<BuyCouponPackageModel>
                {
                    Code = 0,
                    Message = "抱歉,该礼包不存在"
                };
            }
            if (packageRule.Status == PackageStatus.OffLine)
            {
                return new ContractModel.ResponseModel<BuyCouponPackageModel>
                {
                    Code = 0,
                    Message = "抱歉,该礼包已下线"
                };
            }
            if (packageRule.EndTime <= DateTime.Now)
            {
                return new ContractModel.ResponseModel<BuyCouponPackageModel>
                {
                    Code = 0,
                    Message = "抱歉，来晚了，活动已结束"
                };
            }
            if (packageRule.StartTime > DateTime.Now)
            {
                return new ContractModel.ResponseModel<BuyCouponPackageModel>
                {
                    Code = 0,
                    Message = "暂未开始,敬请期待"
                };
            }
            #endregion

            #region 2.判断限购
            var limitID = string.Empty;
            if (packageRule.LimitCount.HasValue)
            {
                // 限购判断
                var statics = await buyStatisticsRepo.UpdateBuyStatistics(new BuyStatistics
                {
                    Channel = 1,
                    MallID = packageRule.MallID,
                    RuleID = packageRule.ID,
                    UID = uid,
                }, packageRule.LimitCount.Value);
                if (statics == null)
                {
                    return new ContractModel.ResponseModel<BuyCouponPackageModel>
                    {
                        Code = 0,
                        Message = $"抱歉,该礼包每人限购{packageRule.LimitCount.Value}件"
                    };
                }
                limitID = statics.ID;
            }
            #endregion

            #region 3.下单
            var result = await LockStock(packageRule.MallID, packageRule.ID, async () =>
             {
                 return await SumbitOrder(packageRule, request, cardRes.Data);
             });
            if (!string.IsNullOrEmpty(result.Item1))
            {
                if (!string.IsNullOrEmpty(limitID))
                {
                    // 还原限购
                    await buyStatisticsRepo.ResetBuyStatistics(limitID, 1);
                }
                return new ContractModel.ResponseModel<BuyCouponPackageModel>
                {
                    Code = 0,
                    Message = result.Item1
                };
            }
            #endregion
            return new ContractModel.ResponseModel<BuyCouponPackageModel>
            {
                Data = new BuyCouponPackageModel
                {
                    OrderID = result.Item2.ID,
                    PayOrderID = result.Item2.PayOrderID
                }
            };
        }


        public static async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayOrderNotify(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();

            var order = await couponPackageOrderRepo.GetAsync(e => e.OrderTradeNo == notify.OrderNo);
            if (order == null)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "支付订单不存在";
                return result;
            }
            var logs = new List<string>();
            if (order.PayOrderStatus != PayOrderStatus.WaitPay)
            {
                logs.Add(string.Format("支付中心 ---> 交易号为:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, order.PayOrderID));
                await BatchAddOrderLog(order, logs);
                result.Code = 1;
                result.Message = "订单状态不是待支付状态";
                return result;
            }

            try
            {
                #region 查询支付中心订单信息
                var payorder = await PayService.Instance.GetOrderInfoAsync(new OrderLogRequest
                {
                    MallId = order.MallID,
                    OrderId = notify.OrderNo,
                    UserId = order.UserId,
                });
                if (payorder.Code != 1)
                {
                    result.Code = 0;
                    result.Message = "支付单不存在";
                    return result;
                }
                if (payorder.Data == null || payorder.Data.State != PayCenter.Enum.PayState.Success)
                {
                    result.Code = 0;
                    result.Message = "支付单未支付成功";
                    return result;
                } 
                #endregion

                var u_order = await couponPackageOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID && e.PayOrderStatus == PayOrderStatus.WaitPay, MLong_CustomRepostory<CouponPackageOrder>.Update
                    .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                    .Set(e => e.PayOrderStatus, PayOrderStatus.Payed)
                    .Set(e => e.PayTime, notify.PaymentTime).Set(e => e.PayType, (Mc.Mall.Enum.PayType)notify.PayChannel));
                if (u_order == null)
                {
                    logs.Add(string.Format("支付中心 ---> 交易号为:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, order.PayOrderID));
                    await BatchAddOrderLog(order, logs);
                    result.Code = 1;
                    result.Message = "订单状态不是待支付状态";
                    return result;
                }
                var payMoney = order.Amount;
                if (payMoney != (double)notify.Amount)
                {
                    logs.Add(string.Format("支付中心 --->支付完成,但交易号为:{0}的订单支付价格{1}不等于订单价格{2}", order.OrderTradeNo, notify.Amount, payMoney));
                    await BatchAddOrderLog(order, logs);
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = "订单价格有误";
                    return result;
                }
                logs.Add("业务系统 --->完成支付,等待发券");
                await BatchAddOrderLog(order, logs);
                new Task(async () =>
                {
                    await SendCoupon(order);
                }).Start();
                result.Code = CodeEnum.Success.GetValue();
                return result;
            }
            catch (Exception ex)
            {
                logs.Add(string.Format("支付成功,储值卡充值异常{0}", ex.Message));
                await BatchAddOrderLog(order, logs);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 执行发券
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static async Task<bool> SendCoupon(CouponPackageOrder order)
        {
            if (order.SendCouponStatus == SendCouponStatus.Success)
                return true;
            var userCouponList = new ConcurrentBag<SendCoupon_UserInfo>();
            
            foreach (var couponPack in order.SendCoupons)
            {
                couponPack.SendCouponDetails.ForEach(e =>
                {
                    for (int i = 0; i < e.Count; i++)
                    {
                        userCouponList.Add(new SendCoupon_UserInfo
                        {
                            Mobile = order.Mobile,
                            CardNo = order.CardNo,
                            PICMID = e.PutInID,
                            UserID = order.UserId,
                            UserName = order.UserName,
                            TraceID = e.TraceID + i,
                            BussinessID = order.OrderNo
                        });
                    }
                });
            }
            var sendRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
            {
                MallID = order.MallID,
                ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                ChangeChannel = CouponChangeChannelV2.PackageSpree,
                IsAllSuccess = true,
                ChangePlatform = CouponChangePlatformV2.Web,
                UserList = userCouponList.ToList()
            });
            order.SendCouponStatus = SendCouponStatus.Fail;
            if (sendRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                await AddOrderLog(order, "券中心--->发券失败，" + sendRes.Message);
            }
            else if (sendRes.Data.Any(e => e.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success))
            {
                await AddOrderLog(order, "券中心--->发券失败，" + sendRes.Message);
            }
            else
            {
                order.SendCouponStatus = SendCouponStatus.Success;
                foreach (var couponPack in order.SendCoupons)
                {
                    couponPack.SendCouponDetails.ForEach(e =>
                    {
                        var coupons = sendRes.Data.Where(f => f.PICMID == e.PutInID);
                        e.Status = SendCouponStatus.Fail;
                        if (coupons != null && coupons.Count() > 0)
                        {
                            e.Status = SendCouponStatus.Success;
                            e.ExpiredTime = coupons.FirstOrDefault().OverdueTime;
                            e.EffectTime = coupons.FirstOrDefault().EnableTime;
                            e.VCodes = coupons.Select(f => f.VCode).ToList();
                        }
                    });
                }
            }

            await couponPackageOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, MLong_CustomRepostory<CouponPackageOrder>.Update
                    .Set(e => e.SendCouponStatus, order.SendCouponStatus)
                    .Set(e => e.SendCoupons, order.SendCoupons));

            await AddOrderLog(order, "券中心--->发券成功");
            return order.SendCouponStatus == SendCouponStatus.Success;
        }

        private static async Task<Tuple<string, CouponPackageOrder>> SumbitOrder(CouponPackageRule packageRule,
            BuyCouponPackageRequest buyPackageRequest, ClientUser.Service.ContractModel.UserCModelForOpen cardModel)
        {
            var buyPackages = buyPackageRequest.BuyPackages;
            var sendCoupons = new List<SendCoupon>();
            var logs = new List<string>();
            packageRule = await couponPackageRuleRepo.GetAsync(packageRule.ID);
            foreach (var package in packageRule.CouponPackages)
            {
                var buy_package = buyPackages.FirstOrDefault(e => e.PackageID == package.PackageID);
                if (buy_package == null)
                    return new Tuple<string, CouponPackageOrder>("抱歉,礼包套餐不存在", null);
                var buy_coupons = package.PutInCoupons.Where(e => buy_package.CouponIDs.Contains(e.ID));
                if(buy_coupons.Count() == 0)
                {
                    return new Tuple<string, CouponPackageOrder>($"请先选择【{package.PackageName}】里的券", null);
                }
                if (package.NumType != NumType.All && (buy_coupons.Count() == 0 || buy_coupons.Count() > package.Num))
                    return new Tuple<string, CouponPackageOrder>($"抱歉,套餐【{package.PackageName}】最多可选择{package.Num}种券", null);
                else if (package.NumType == NumType.All && (buy_coupons.Count() != package.Num))
                    return new Tuple<string, CouponPackageOrder>($"抱歉,套餐【{package.PackageName}】默认需全选", null);
                var send_coupon = new SendCoupon
                {
                    Num = package.Num,
                    NumType = package.NumType,
                    PackageID = package.PackageID,
                    PackageName = package.PackageName,
                    SendCouponDetails = new List<SendCouponDetail>()
                };
                foreach (var buy_coupon in buy_coupons)
                {
                    buy_coupon.CouponStatus = TakeStatus.NotHave;
                    if (buy_coupon.StoreCount >= buy_coupon.CountPerTimes)
                    {
                        buy_coupon.StoreCount -= buy_coupon.CountPerTimes;
                        buy_coupon.CouponStatus = TakeStatus.HaveMore;
                        send_coupon.SendCouponDetails.Add(new SendCouponDetail
                        {
                            Count = buy_coupon.CountPerTimes,
                            ID = buy_coupon.ID,
                            PutInID = buy_coupon.PutInID,
                            Status = SendCouponStatus.Not,
                            VorcherName = buy_coupon.VorcherName,
                            VoucherType = buy_coupon.VoucherType,
                            VoucherTypeName = buy_coupon.VoucherTypeName,
                            TraceID = Mc.Util.GUDIHelper.GetBy32()
                        });
                    }
                    else
                    {
                        return new Tuple<string, CouponPackageOrder>("抱歉,该礼包已售罄", null);
                    }
                }

                if (package.PutInCoupons.Count(e => e.CouponStatus == TakeStatus.HaveMore) != buy_coupons.Count())
                    return new Tuple<string, CouponPackageOrder>("抱歉,该礼包已售罄", null);
                sendCoupons.Add(send_coupon);
            }
            // 更新礼包
            packageRule.BuyCount = packageRule.BuyCount+1;
            await couponPackageRuleRepo.FindOneAndUpdateAsync(e => e.ID == packageRule.ID, packageRule);
            // 订单信息处理
            var order = new CouponPackageOrder
            {
                Amount = packageRule.Price,
                MallID = packageRule.MallID,
                Photo = packageRule.Photo,
                CreateTime = DateTime.Now,
                MallName = packageRule.MallName,
                PayOrderStatus = Mall.Enum.PayOrderStatus.WaitPay,
                RuleID = packageRule.ID,
                RuleName = packageRule.Name,
                UserId = cardModel.UID,
                CardId = cardModel.CardID,
                CardName = cardModel.CardTitle,
                CardNo = cardModel.CardNo,
                Mobile = cardModel.Mobile,
                UserName = cardModel.UserName,
                SendCouponStatus = SendCouponStatus.Not,
                SendCoupons = sendCoupons,
                OrderNo = "CS" + await autoIncrementedRepo.GetSerialNumberWidthMallID("CouponPackageOrder", "OrderNo", packageRule.MallID),
                OrderTradeNo = await GetOrderTradeNo(packageRule.MallID),
            };
            order.ExpiredTime = order.CreateTime.AddMinutes(15);
            if (order.Amount == 0)
            {
                order.PayOrderStatus = PayOrderStatus.Payed;
                order.PayTime = DateTime.Now;
            }
            await couponPackageOrderRepo.InsertAsync(order);
            if (order.Amount > 0)
            {
                logs.Add("业务系统--->扣减库存成功,已下单，未支付");
                var payOrder = new PayOrderRequest
                {
                    OrderNo = order.OrderTradeNo,
                    Amount = (decimal)order.Amount,
                    MallId = order.MallID,
                    OrderDes = string.Format("购买大礼包：{0}元", order.Amount > 1 ? order.Amount.ToString("#.##") : order.Amount.ToString("0.##")),
                    UserId = order.UserId,
                    ExpireMintues = 15,//订单过期时间
                    PayTarget = 19,
                    ReturnUrl = buyPackageRequest.CallbackUrl + order.ID + "&pid=" + order.RuleID,
                    CreateTime = DateTime.Now
                };
                PayResponse<PayCenter.Protocol.Responses.PayOrderResponse> createPayOrder = null;
                try
                {
                    createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                }
                catch (Exception ex)
                {
                    createPayOrder = new PayResponse<PayCenter.Protocol.Responses.PayOrderResponse> { 
                        Code = 0,
                        Message = ex.Message
                    };
                }
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    logs.Add(string.Format("业务系统--->创建支付中心支付单失败，{0}", createPayOrder.Message));
                    // 退还库存
                    await CancelOrderStock(packageRule, order);
                    await couponPackageOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderStatus, PayOrderStatus.Cencel));
                    logs.Add("业务系统--->还原大礼包库存");
                    await BatchAddOrderLog(order, logs);
                    return new Tuple<string, CouponPackageOrder>("创建支付单失败", null);
                }
                string payOrderId = createPayOrder.Data.PayOrderId;
                order = await couponPackageOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, payOrderId));
                logs.Add(string.Format("业务系统--->创建支付中心支付单成功,更新PayOrderID为{0}", payOrderId));
            }
            else
            {
                logs.Add("业务系统--->扣减库存成功,已下单，0元已支付");
                // 发券
                var s_rl = await SendCoupon(order);
                if (!s_rl)
                {
                    // 发券失败，还原库存
                    await CancelOrderStock(packageRule, order);
                    await couponPackageOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderStatus, PayOrderStatus.Cencel));
                    logs.Add("业务系统--->发券失败，还原大礼包库存");
                }
            }
            await BatchAddOrderLog(order, logs);
            return new Tuple<string, CouponPackageOrder>("", order);
        }

        private static async Task BatchAddOrderLog(CouponPackageOrder order, List<string> msgs)
        {
            var logs = new List<OrderLog>();
            var index = 0;
            foreach (var msg in msgs)
            {
                logs.Add(new OrderLog
                {
                    CreateTime = DateTime.Now,
                    CreatorID = order.UserId,
                    Creator = order.UserName,
                    Desc = msg,
                    MallID = order.MallID,
                    MallName = order.MallName,
                    OrderID = order.ID,
                    OrderName = order.RuleName,
                    OrderNo = order.OrderNo,
                    Rank = index
                });
                index++;
            }
            await orderLogRepo.InsertBatchAsync(logs);
        }

        private static async Task AddOrderLog(CouponPackageOrder order, string msg)
        {
            var log = new OrderLog
            {
                CreateTime = DateTime.Now,
                CreatorID = order.UserId,
                Creator = order.UserName,
                Desc = msg,
                MallID = order.MallID,
                MallName = order.MallName,
                OrderID = order.ID,
                OrderName = order.RuleName,
                OrderNo = order.OrderNo,
                Rank = 0
            };
            await orderLogRepo.InsertAsync(log);
        }


        /// <summary>
        /// 生成交易单号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static async Task<string> GetOrderTradeNo(long mid,string prex = "tde_pack")
        {
            var no = await autoIncrementedRepo.GetSerialNumberWidthMallID("CouponPackageOrder", "OrderTradeNo", mid);
            return string.Format("{0}{1}_{2}", prex, Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd")).ToString("X"), no);
        }

        /// <summary>
        /// 查询大礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<CouponPackageRuleModel>> GetCouponPackage(GetCouponPackageRequest request)
        {
            var packageRule = await couponPackageRuleRepo.GetAsync(e =>
                !e.IsDel && e.ID == request.ID && e.MallID == request.Mallid);
            //ToString("0.##")
            if (packageRule == null || packageRule.Status == PackageStatus.OffLine)
            {
                return new ContractModel.ResponseModel<CouponPackageRuleModel>
                {
                    Code = 0,
                    Message = "礼包已下线"
                };
            }
            

            var rtModel = new CouponPackageRuleModel
            {
                ID = packageRule.ID,
                Name = packageRule.Name,
                Photo = packageRule.Photo,
                RuleStatus = PackageRuleStatus.Normal,
                Price = packageRule.Price > 1 ? packageRule.Price.ToString("#.##") : packageRule.Price.ToString("0.##")
            };

            var packages = new List<PackageModel>();
            packageRule.CouponPackages = packageRule.CouponPackages.OrderByDescending(e => e.Rank).ToList();
            foreach (var package in packageRule.CouponPackages)
            {
                var package_model = new PackageModel
                {
                    Num = package.Num,
                    NumType = package.NumType,
                    PackageID = package.PackageID,
                    PackageName = package.PackageName,
                    CanBuy = false
                };
                package_model.PutInCoupons = package.PutInCoupons.Select(e => new CPPutInCouponModel
                {
                    CountPerTimes = e.CountPerTimes,
                    CouponStatus = e.StoreCount >= e.CountPerTimes ? TakeStatus.HaveMore : TakeStatus.NotHave,
                    StoreCount = e.StoreCount,
                    ID = e.ID,
                    VorcherName = e.VorcherName,
                    VoucherType = e.VoucherType,
                    VoucherTypeName = e.VoucherTypeName,
                    IsSelected = package.NumType == NumType.All ? true : false
                }).ToList();
                if (package_model.PutInCoupons.Count(e => e.CouponStatus == TakeStatus.HaveMore) >= package_model.Num)
                    package_model.CanBuy = true;
                packages.Add(package_model);
            }
            rtModel.Packages = packages;
            rtModel.RuleStatus = packages.All(e => e.CanBuy) ? PackageRuleStatus.Normal : PackageRuleStatus.SellOut;

            if (packageRule.EndTime <= DateTime.Now)
            {
                rtModel.RuleStatus = PackageRuleStatus.Expired;
            }
            if (packageRule.StartTime > DateTime.Now)
            {
                rtModel.RuleStatus = PackageRuleStatus.Before;
            }
            return new ContractModel.ResponseModel<CouponPackageRuleModel>
            {
                Data = rtModel
            };
        }
    }
}
