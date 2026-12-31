using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.IdCheck;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using Mc.Custom.ClientApp.Service.MQBusiness;
using Mc.Custom.Entity.YYWL;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using MongoDB.Repository;
using ShoppingMall.ContractModel.ShoppingService.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class YYWLService
    {
        public static IdCheckResultUserInfoRepo idCheckResultUserInfoRepo => RepositoryContainer.Resolve<IdCheckResultUserInfoRepo>();
        private static MLong_CustomRepostory<ShopMappingForESalesDataSync> shopMappingRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopMappingForESalesDataSync>>();
        private static MLong_CustomRepostory<SalesDataSyncLog> salesDataSyncLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SalesDataSyncLog>>();
        private static MLong_CustomRepostory<DataSyncTime> dataSyncTimeRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<DataSyncTime>>();



        #region 实名认证
        //远洋未来 实名认证
        public async static Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {

            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetIdCheck",
                Args = new List<string> { request.IDCard, request.Name }
            })).ConfigureAwait(false);

            if (member.Code == -1)
                return new RealNameResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

            if (member.Code != (int)CodeEnum.Success)
                return new RealNameResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };

            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<RealNameResultModel>(member.Data);
            if (bindResObj == null)
            {
                return new RealNameResponse { Code = -1, Data = bindResObj, Message = "服务繁忙，请稍后重试" };
            }
            else
            {
                if (bindResObj.error_code == 0)
                {
                    if (string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        var userResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                        {
                            MallID = request.MallID,
                            UID = request.UID
                        });
                        if (userResult.Code == (int)CodeEnum.Success)
                        {
                            request.Mobile = userResult.Data.Mobile;
                        }
                        else
                        {
                            return new RealNameResponse { Code = -1, Message = "用户信息不存在" };
                        }
                    }

                    #region 将会员相关信息传递给下线crm
                    var ResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MVip.Contract.Model.CheckIdCardModel>(member.Data);
                    var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = request.MallID,
                        Method = "UpdateVipRealName",
                        Args = new List<string> { "", request.Mobile, ResObj.result.realName, ResObj.result.cardNo, ResObj.result.details.birth, ResObj.result.details.sex == "0" ? "F" : "M", ResObj.result.details.addr, ResObj.result.details.province, ResObj.result.details.city, ResObj.result.details.area, "1" }
                    })).ConfigureAwait(false);
                    //if (result.Code == -1)
                    //    return new RealNameResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };

                    //if (result.Code != (int)CodeEnum.Success)
                    //    return new RealNameResponse { Code = (int)CodeEnum.Error, Message = result.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : result.Message };
                    var bindUpdateResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<UpdateVipRealNameModel>(member.Data);
                    #endregion

                    //更新会员资料
                    var mallcardResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        Mobile = request.Mobile,
                        ISRealBonus = false
                    });
                    if (mallcardResult.Code != (int)CodeEnum.Success)
                    {
                        return new RealNameResponse { Code = -1, Message = "会员信息不存在或已冻结" };
                    }
                    var postMallCardResult = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(new ClientUser.Service.ContractModel.MallCardPostRequestV2()
                    {
                        MallCardPostCModel = new ClientUser.Service.ContractModel.MallCardPostCModel()
                        {
                            MallID = request.MallID,
                            UID = request.UID,
                            Mobile = request.Mobile,
                            ID = mallcardResult.Data.ID,
                            DataSource = Mall.Enum.DataSource.Web,
                            BusinessSourceData = request.BusinessSourceData,
                            BusinessSourceID = request.BusinessSourceID
                        },
                        UserInfo = $"{{\"UserName\":\"{request.Name}\",\"IDNum\":\"{request.IDCard}\"}}"
                    });
                    if (postMallCardResult.Code == (int)CodeEnum.Success || postMallCardResult.Code == (int)CodeEnum.UserIsMember)
                    {
                        //保存
                        var idCheckResult = Newtonsoft.Json.JsonConvert.DeserializeAnonymousType(member.Data, new { result = new Entity.IdCheck.IdCheckResultUserInfo() });
                        idCheckResult.result.MallID = request.MallID;
                        idCheckResult.result.UID = request.UID;
                        await idCheckResultUserInfoRepo.InsertAsync(idCheckResult.result);

                        return new RealNameResponse { Code = 1 };
                    }
                    else
                    {
                        return new RealNameResponse() { Code = postMallCardResult.Code, Message = postMallCardResult.Message };
                    }
                }
                else
                {
                    return new RealNameResponse() { Code = 0, Message = bindResObj.reason };
                }
            }
        }

        /// <summary>
        /// 获取清零积分
        /// </summary>
        /// <param name="uID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ResponseModel<string>> GetUserExpiredBonus(long uid, BaseMallIdRequest request)
        {

            var card_res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest { 
                MallID = request.Mallid,
                UserID = uid
            });
            if(card_res.Code!=1|| card_res.Data == null)
            {
                return new ResponseModel<string> { Code = 1, Data = "" };
            }
            var clean_res = await MallCardOutSideHelper.QueryCleanupBonusAsync(new MVip.Contract.Param.QueryCleanupBonusParam { 
                MallID = request.Mallid,
                QueryMode = new QueryMode { 
                    DisplayCardNo = card_res.Data.CardNo,
                    CardNo = card_res.Data.RefID,
                    Mobile = card_res.Data.Mobile
                }
            });
            if(clean_res.Code == 1 && clean_res.Data != null)
            {
                return new ResponseModel<string> { 
                    Data = $"您有{clean_res.Data.Bonus}积分将于{clean_res.Data.ExpireDate.Value.ToString("yyyy年MM月dd日 HH:mm:ss")}到期，请尽快使用"
                };
            }
            return new ResponseModel<string> { Code = 1, Data = "" };
        }

        /// <summary>
        /// 是否已认证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<RealNameResponse> IdCheckPass(RealNameRequest request)
        {
            var dbResult = await idCheckResultUserInfoRepo.GetAsync(request.MallID, request.UID);
            if (dbResult == null)
            {
                return new RealNameResponse() { Data = new RealNameResultModel() { error_code = 1 } };
            }
            else
            {
                return new RealNameResponse()
                {
                    Data = new RealNameResultModel()
                    {
                        error_code = 0,
                        realName = dbResult.realName,
                        cardNo = $"{dbResult.cardNo.Substring(0, 1)}xxxxxxxxxxxxxx{dbResult.cardNo.Substring(dbResult.cardNo.Length - 1)}"
                    }
                };
            }
        }

        #endregion

        #region 电商销售数据同步
        /// <summary>
        /// 每日获取已完成订单
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> ECSalesDataSync(long mallid = 10054)
        {
            new Task(async () =>
            {
                var syncTime = await dataSyncTimeRepository.GetAsync(e => e.MallID == mallid && e.Table == "ShopMappingForESalesDataSync");
                if (syncTime == null)
                {
                    syncTime = new DataSyncTime
                    {
                        FirstTime = DateTime.Today.AddDays(-1),
                        MallID = mallid,
                        Table = "ShopMappingForESalesDataSync",
                        LastTime = DateTime.Now
                    };
                }
                else
                {
                    syncTime.FirstTime = syncTime.LastTime >= DateTime.Today ? DateTime.Today.AddDays(-1) : syncTime.LastTime;
                    syncTime.LastTime = DateTime.Now;
                }
                var orderRes = ShoppingMall.Service.Client.APIClient.GetInstance.GetCompletedOrders(new ShoppingMall.ContractModel.ShoppingService.Order.GetCompletedOrderRequest
                {
                    MallID = mallid,
                    pageIndex = 1,
                    pageSize = 999,
                    ReceiptTimeStart = syncTime.FirstTime,
                    ReceiptTimeEnd = syncTime.LastTime
                });

                if (orderRes.Code == 1 && orderRes.Data != null && orderRes.Data.OrderCount > 0)
                {
                    foreach (var order in orderRes.Data.OrderSModels)
                    {
                        if (order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity) == 0)
                        {
                            // 数量为0不同步
                            continue;
                        }
                        //if (order.OrderItem.TotalPrice2 <= 0)
                        //{
                        //    continue;
                        //}
                        if (order.OrderItem.ShopID == 0)
                        {
                            await AddSalesOrderSyncLog(order.OrderItem, "订单商户ID不存在");
                            continue;
                        }

                        var shopMapping = await shopMappingRepository.GetAsync(e => e.MallID == order.OrderItem.MallID
                            && !e.IsDel && e.Status == Mall.Enum.Status.Normal && e.ShopID == order.OrderItem.ShopID);
                        if (shopMapping == null)
                        {
                            await AddSalesOrderSyncLog(order.OrderItem, "商户基础信息映射不存在或已冻结");
                            continue;
                        }
                        if (order.OrderDetailItems == null || order.OrderDetailItems.Count == 0)
                        {
                            await AddSalesOrderSyncLog(order.OrderItem, "订单未包含购买产品");
                            continue;
                        }

                        var salesItems = new List<object>();
                        decimal discounts = 0;
                        order.OrderDetailItems.ForEach(e =>
                        {
                            var discount = e.Price * (e.Quantity - e.BackQuantity) - (decimal)e.SubTotalPrice2;
                            discounts += discount;
                        });
                        salesItems.Add(new
                        {
                            salesLineNumber = 1,
                            salesman = new List<string> { "" },
                            itemCode = shopMapping.ItemCode,
                            itemOrgId = shopMapping.ItemOrgId,
                            itemLotNum = "*",
                            serialNumber = "",
                            inventoryType = 0,
                            qty = order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity),
                            itemDiscountLess = 0,
                            totalDiscountLess = 0,
                            netAmount = order.OrderItem.TotalPrice2 + discounts,
                            salesItemRemark = "",
                            extendParameter = ""
                        });
                        var sale_param = new
                        {
                            apiKey = "CRMINT",//CRMINT
                            signature = "",
                            docKey = $"{order.OrderItem.MallID}{order.OrderItem.ID.ToString().PadLeft(5, '0')}",
                            transHeader = new
                            {
                                txDate = order.OrderItem.PayTime.Value.ToString("yyyy-MM-dd"),
                                ledgerDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                storeCode = shopMapping.StoreCode,
                                tillId = shopMapping.TillId,
                                docNo = order.OrderItem.OrderNo
                            },
                            salesTotal = new
                            {
                                cashier = shopMapping.Cashier,
                                netQty = order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity),
                                netAmount = order.OrderItem.TotalPrice2 + discounts,
                                //extendParameter = "AT,K",
                                calculateVipBonus = "0"
                            },
                            salesItem = salesItems,
                            salesTender = new List<object> {
                            new {
                                baseCurrencyCode=shopMapping.BaseCurrencyCode,
                                tenderCode="XP",//实付总金额
                                payAmount = order.OrderItem.TotalPrice2,
                                baseAmount =  order.OrderItem.TotalPrice2,
                                excessAmount=0.0,
                                extendParameter=""
                            },
                             new {
                                baseCurrencyCode=shopMapping.BaseCurrencyCode,
                                tenderCode="XK",//优惠总金额
                                payAmount = discounts,
                                baseAmount =  discounts,
                                excessAmount=0.0,
                                extendParameter=""
                            }
                }
                        };
                        var sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param);
                        try
                        {
                            var syncResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                            {
                                MallID = order.OrderItem.MallID,
                                Method = "SalesTransaction",
                                Args = new List<string> { sale_param_str }
                            });
                            if (!syncResult.Data.IsSuccess)
                            {
                                await AddSalesOrderSyncLog(order.OrderItem, "同步失败_" + syncResult.Data.ExceptionMessage);
                                continue;
                            }
                            await AddSalesOrderSyncLog(order.OrderItem, "同步成功", true);
                        }
                        catch (Exception ex)
                        {
                            await AddSalesOrderSyncLog(order.OrderItem, "同步失败_" + ex.Message);
                            continue;
                        }
                    }
                }
                await dataSyncTimeRepository.FindOneAndUpdateAsync(e => e.MallID == syncTime.MallID && e.Table == syncTime.Table, syncTime, isUpsert: true);
            }).Start();

            return new ResponseModel { };
        }


        public static async Task AddSalesOrderSyncLog(ShoppingMall.ContractModel.ShoppingService.Order.OrderItem order, string message, bool issuccess = false)
        {
            await salesDataSyncLogRepository.InsertAsync(new SalesDataSyncLog
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ShopID = order.ShopID,
                SyncResult = issuccess,
                SyncTime = DateTime.Now,
                TradeTime = order.ReceiptTime,
                ErrLog = message
            });
        }

        public static async Task<MQNoResultResponse> SalesOrderfRefundSuccessNotify(PostReturnSaleToMQTaskModel data)
        {
            var orderList = ShoppingMall.Service.Client.APIClient.GetInstance.GetReturnOrderBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetReturnOrderBatchRequest
            {
                MallID = data.MallID,
                ReturnOrderIds = new List<long> { data.ReturnOrderID }
            });
            var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
            {
                MallID = data.MallID,
                OrderIds = new List<long> { data.OrderID }
            });
            if (orderList.Code == 1 && orderList.Data != null && orderList.Data.ReturnOrderCount > 0)
            {
                var order = orderList.Data.ReturnOrderSModels.FirstOrDefault();
                if (response.Code == 1 && response.Data != null && response.Data.OrderSModels.Any())
                {
                    await SalesOrderRefundService.SalesOrderRefund_YYWL(data, order.ReturnOrderItem, response.Data.OrderSModels.FirstOrDefault().OrderItem.PayTime.Value, response.Data.OrderSModels.FirstOrDefault().OrderItem.TotalPrice + response.Data.OrderSModels.FirstOrDefault().OrderItem.PostFee);
                }
                await SyncOrdersToCRM(order);
            }
            return new MQNoResultResponse { };
        }

        public static async Task<MQNoResultResponse> SalesOrderfPaySuccessNotify(PostSaleToMQTaskModel data)
        {
            var orderList = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
            {
                MallID = data.MallID,
                OrderIds = new List<long> { data.OrderID }
            });
            if (orderList.Code == 1 && orderList.Data != null && orderList.Data.OrderCount > 0)
            {
                var order = orderList.Data.OrderSModels.FirstOrDefault();
                await SalesOrderPayService.SalesOrderPay_YYWL(data, order.OrderItem);
                await SyncOrdersToCRM(order);
            }
            return new MQNoResultResponse { };
        }


        public static async Task SyncOrdersToCRM(OrderSModel order)
        {
            if (order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity) == 0)
            {
                // 数量为0不同步
                return;
            }

            if (order.OrderItem.ShopID == 0)
            {
                await AddSalesOrderSyncLog(order.OrderItem, "订单商户ID不存在");
                return;
            }

            var shopMapping = await shopMappingRepository.GetAsync(e => e.MallID == order.OrderItem.MallID
                && !e.IsDel && e.Status == Mall.Enum.Status.Normal && e.ShopID == order.OrderItem.ShopID);
            if (shopMapping == null)
            {
                await AddSalesOrderSyncLog(order.OrderItem, "商户基础信息映射不存在或已冻结");
                return;
            }
            if (order.OrderDetailItems == null || order.OrderDetailItems.Count == 0)
            {
                await AddSalesOrderSyncLog(order.OrderItem, "订单未包含购买产品");
                return;
            }

            var salesItems = new List<object>();
            decimal discounts = 0;
            order.OrderDetailItems.ForEach(e =>
            {
                var discount = e.Price * (e.Quantity - e.BackQuantity) - (decimal)e.SubTotalPrice2;
                discounts += discount;
            });
            salesItems.Add(new
            {
                salesLineNumber = 1,
                salesman = new List<string> { "" },
                itemCode = shopMapping.ItemCode,
                itemOrgId = shopMapping.ItemOrgId,
                itemLotNum = "*",
                serialNumber = "",
                inventoryType = 0,
                qty = order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity),
                itemDiscountLess = 0,
                totalDiscountLess = 0,
                netAmount = order.OrderItem.TotalPrice2 + discounts,
                salesItemRemark = "",
                extendParameter = ""
            });
            var sale_param = new
            {
                apiKey = "CRMINT",//CRMINT
                signature = "",
                docKey = $"{order.OrderItem.MallID}{order.OrderItem.ID.ToString().PadLeft(5, '0')}",
                transHeader = new
                {
                    txDate = order.OrderItem.PayTime.Value.ToString("yyyy-MM-dd"),
                    ledgerDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    storeCode = shopMapping.StoreCode,
                    tillId = shopMapping.TillId,
                    docNo = order.OrderItem.OrderNo
                },
                salesTotal = new
                {
                    cashier = shopMapping.Cashier,
                    netQty = order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity),
                    netAmount = order.OrderItem.TotalPrice2 + discounts,
                    //extendParameter = "AT,K",
                    calculateVipBonus = "0"
                },
                salesItem = salesItems,
                salesTender = new List<object> {
                            new {
                                baseCurrencyCode=shopMapping.BaseCurrencyCode,
                                tenderCode="XP",//实付总金额
                                payAmount = order.OrderItem.TotalPrice2,
                                baseAmount =  order.OrderItem.TotalPrice2,
                                excessAmount=0.0,
                                extendParameter=""
                            },
                             new {
                                baseCurrencyCode=shopMapping.BaseCurrencyCode,
                                tenderCode="XK",//优惠总金额
                                payAmount = discounts,
                                baseAmount =  discounts,
                                excessAmount=0.0,
                                extendParameter=""
                            }
                }
            };
            var sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param);
            try
            {
                var syncResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = order.OrderItem.MallID,
                    Method = "SalesTransaction",
                    Args = new List<string> { sale_param_str }
                });
                if (!syncResult.Data.IsSuccess)
                {
                    await AddSalesOrderSyncLog(order.OrderItem, "同步失败_" + syncResult.Data.ExceptionMessage);
                    return;
                }
                await AddSalesOrderSyncLog(order.OrderItem, "同步成功", true);
            }
            catch (Exception ex)
            {
                await AddSalesOrderSyncLog(order.OrderItem, "同步失败_" + ex.Message);
                return;
            }
        }

        public static async Task SyncOrdersToCRM(ReturnOrderSModel order)
        {
            var orderLog = new OrderItem
            {
                ID = order.ReturnOrderItem.ID,
                OrderNo = order.ReturnOrderItem.RefundNo,
                MallID = order.ReturnOrderItem.MallID,
                ShopID = order.ReturnOrderItem.ShopID,
                ReceiptTime = order.ReturnOrderItem.ReturnedTime
            };

            if (order.ReturnOrderDetailList == null || order.ReturnOrderDetailList.Count == 0)
            {
                await AddSalesOrderSyncLog(orderLog, "订单未包含购买产品");
                return;
            }

            if (order.ReturnOrderDetailList.Sum(e => e.BackQuantity) == 0)
            {
                // 数量为0不同步
                return;
            }


            if (order.ReturnOrderItem.ShopID == 0)
            {
                await AddSalesOrderSyncLog(orderLog, "订单商户ID不存在");
                return;
            }

            var shopMapping = await shopMappingRepository.GetAsync(e => e.MallID == order.ReturnOrderItem.MallID
                && !e.IsDel && e.Status == Mall.Enum.Status.Normal && e.ShopID == order.ReturnOrderItem.ShopID);
            if (shopMapping == null)
            {
                await AddSalesOrderSyncLog(orderLog, "商户基础信息映射不存在或已冻结");
                return;
            }

            var salesItems = new List<object>();
            decimal totalAmount = 0;
            decimal refundAmount = order.ReturnOrderItem.ReturnAmount;
            order.ReturnOrderDetailList.ForEach(e =>
            {
                totalAmount += e.Price * e.BackQuantity;
            });

            salesItems.Add(new
            {
                salesLineNumber = 1,
                salesman = new List<string> { "" },
                itemCode = shopMapping.ItemCode,
                itemOrgId = shopMapping.ItemOrgId,
                itemLotNum = "*",
                serialNumber = "",
                inventoryType = 0,
                qty = -order.ReturnOrderDetailList.Sum(e => e.BackQuantity),
                itemDiscountLess = 0,
                totalDiscountLess = 0,
                netAmount = -totalAmount,
                salesItemRemark = "",
                extendParameter = ""
            });
            var sale_param = new
            {
                apiKey = "CRMINT",//CRMINT
                signature = "",
                docKey = $"refund{order.ReturnOrderItem.MallID}{order.ReturnOrderItem.ID.ToString().PadLeft(5, '0')}",
                transHeader = new
                {
                    txDate = order.ReturnOrderItem.ReturnedTime.Value.ToString("yyyy-MM-dd"),
                    ledgerDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    storeCode = shopMapping.StoreCode,
                    tillId = shopMapping.TillId,
                    docNo = order.ReturnOrderItem.RefundNo
                },
                salesTotal = new
                {
                    cashier = shopMapping.Cashier,
                    netQty = -order.ReturnOrderDetailList.Sum(e => e.BackQuantity),
                    netAmount = -totalAmount,
                    //extendParameter = "AT,K",
                    calculateVipBonus = "0"
                },
                salesItem = salesItems,
                salesTender = new List<object> {
                            new {
                                baseCurrencyCode=shopMapping.BaseCurrencyCode,
                                tenderCode="XP",//实付总金额
                                payAmount = -refundAmount,
                                baseAmount =  -refundAmount,
                                excessAmount=0.0,
                                extendParameter=""
                            },
                             new {
                                baseCurrencyCode=shopMapping.BaseCurrencyCode,
                                tenderCode="XK",//优惠总金额
                                payAmount = -(totalAmount - refundAmount),
                                baseAmount =  -(totalAmount - refundAmount),
                                excessAmount=0.0,
                                extendParameter=""
                            }
                }
            };
            var sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param);
            try
            {
                var syncResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                {
                    MallID = order.ReturnOrderItem.MallID,
                    Method = "SalesTransaction",
                    Args = new List<string> { sale_param_str }
                });
                if (!syncResult.Data.IsSuccess)
                {
                    await AddSalesOrderSyncLog(orderLog, "同步失败_" + syncResult.Data.ExceptionMessage);
                    return;
                }
                await AddSalesOrderSyncLog(orderLog, "同步成功", true);
            }
            catch (Exception ex)
            {
                await AddSalesOrderSyncLog(orderLog, "同步失败_" + ex.Message);
                return;
            }
        }
        #endregion

    }
}
