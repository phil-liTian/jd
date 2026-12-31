using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.IdCheck;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.XAJAH;
using Mc.Custom.Entity.YYWL;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using MongoDB.Repository;
using Newtonsoft.Json;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{

    /// <summary>
    /// 西安 静安荟
    /// </summary>
    public class XAJAHService
    {
        private static MLong_CustomRepostory<ShopMappingForESalesDataSync> shopMappingRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ShopMappingForESalesDataSync>>();
        private static MLong_CustomRepostory<SalesDataSyncLog> salesDataSyncLogRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<SalesDataSyncLog>>();

        #region MQ 订阅消息 电商销售数据同步
        /// <summary>
        /// 日志记录
        /// </summary>
        /// <param name="order"></param>
        /// <param name="message"></param>
        /// <param name="issuccess"></param>
        /// <returns></returns>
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

        public static async Task<MQNoResultResponse> SalesOrderfRefundSuccessNotify(PostReturnSaleToMQTaskModel data, bool productNo = false)
        {
            var orderList = ShoppingMall.Service.Client.APIClient.GetInstance.GetReturnOrderBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetReturnOrderBatchRequest
            {
                MallID = data.MallID,
                ReturnOrderIds = new List<long> { data.ReturnOrderID }
            });
            if (orderList.Code == 1 && orderList.Data != null && orderList.Data.ReturnOrderCount > 0)
            {
                var order = orderList.Data.ReturnOrderSModels.FirstOrDefault();
                await SyncOrdersToCRM(order, productNo);
            }
            return new MQNoResultResponse { };
        }

        public static async Task<MQNoResultResponse> SalesOrderfPaySuccessNotify(PostSaleToMQTaskModel data, bool productNo = false)
        {
            var orderList = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
            {
                MallID = data.MallID,
                OrderIds = new List<long> { data.OrderID }
            });
            if (orderList.Code == 1 && orderList.Data != null && orderList.Data.OrderCount > 0)
            {
                var order = orderList.Data.OrderSModels.FirstOrDefault();
                await SyncOrdersToCRM(order, productNo);
            }
            return new MQNoResultResponse { };
        }


        public static async Task SyncOrdersToCRM(OrderSModel order, bool productNo = false)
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
            PayMap payMap = null;
            var KC_PayTypeMap = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "KC_PayTypeMap",
                MallID = order.OrderItem.MallID,
            });
            if (KC_PayTypeMap.Code == 1 && KC_PayTypeMap.Data != null)
            {
                payMap = Newtonsoft.Json.JsonConvert.DeserializeObject<PayMap>(KC_PayTypeMap.Data.ConfigValue);
            }

            bool isVouchers = false; //是否为代金券，特殊处理优惠金额
            decimal promotionPrice = 0;
            if (order.OrderPromotionDetailItems != null && order.OrderPromotionDetailItems.Count > 0)
            {
                foreach (var promotionItem in order.OrderPromotionDetailItems)
                {
                    if (promotionItem.PromotionItems != null && promotionItem.PromotionItems.Count > 0)
                    {
                        foreach (var item in promotionItem.PromotionItems)
                        {
                            if (payMap != null && payMap.Voucher.Contains((int)item.Type) || (item.Type == PromotionType.Vouchers))
                            {
                                isVouchers = true;
                                promotionPrice += item.PromotionPrice;
                            }
                        }
                    }
                }
            }


            var salesItems = new List<object>();
            decimal discounts = 0;
            order.OrderDetailItems.ForEach(e =>
            {
                var discount = e.Price * (e.Quantity - e.BackQuantity) - (decimal)e.SubTotalPrice2;
                discounts += discount;
                salesItems.Add(new
                {
                    salesLineNumber = order.OrderDetailItems.IndexOf(e) + 1,
                    //salesman = new List<string> { "" },
                    itemCode = productNo ? e.ProductSpecCode : shopMapping.ItemCode,
                    itemOrgId = shopMapping.ItemOrgId,
                    itemLotNum = "*",
                    serialNumber = "",
                    inventoryType = 0,
                    qty = e.Quantity - e.BackQuantity,
                    itemDiscountLess = isVouchers ? 0 : discount,//0,//2023.04.19 优惠金额传入itemDiscountLess
                    totalDiscountLess = 0,
                    netAmount = isVouchers ? (decimal)e.SubTotalPrice2 + discount : (decimal)e.SubTotalPrice2  //20230423 + discounts
                    //salesItemRemark = "",
                    //extendParameter = ""
                });
            });
            //salesItems.Add(new
            //{
            //    salesLineNumber = 1,
            //    //salesman = new List<string> { "" },
            //    itemCode = productNo ? order.OrderDetailItems.FirstOrDefault().ProductSpecCode : shopMapping.ItemCode,
            //    itemOrgId = shopMapping.ItemOrgId,
            //    itemLotNum = "*",
            //    serialNumber = "",
            //    inventoryType = 0,
            //    qty = order.OrderDetailItems.Sum(e => e.Quantity - e.BackQuantity),
            //    itemDiscountLess = isVouchers ? 0 : discounts,//0,//2023.04.19 优惠金额传入itemDiscountLess
            //    totalDiscountLess = 0,
            //    netAmount = isVouchers ? order.OrderItem.TotalPrice2 + discounts : order.OrderItem.TotalPrice2 //20230423 + discounts
            //    //salesItemRemark = "",
            //    //extendParameter = ""
            //});

            var configExt = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "KC_apiKey",
                MallID = order.OrderItem.MallID,
            });
            string KC_apiKey = "STANDARD";
            if (configExt.Code == 1 && configExt.Data != null)
            {
                KC_apiKey = configExt.Data.ConfigValue;
            }
            List<object> salesTender = new List<object>();
            if (payMap != null)
            {
                salesTender.Add(
                            new
                            {
                                baseCurrencyCode = shopMapping.BaseCurrencyCode,
                                tenderCode = payMap.PayTypeMap[order.OrderItem.PayType],//XP//实付总金额
                                payAmount = order.OrderItem.TotalPrice2,
                                baseAmount = order.OrderItem.TotalPrice2,
                                excessAmount = 0.0,
                                //extendParameter=""
                            });
                if (isVouchers)
                {
                    salesTender.Add(new
                    {
                        baseCurrencyCode = shopMapping.BaseCurrencyCode,
                        tenderCode = payMap.PayTypeMap[-1],// :"FF",// "ZF",//XK//优惠总金额
                        payAmount = promotionPrice,//discounts,
                        baseAmount = promotionPrice,//discounts,
                        excessAmount = 0.0,
                        //extendParameter=""
                    });
                }
            }
            else
            {
                salesTender.Add(
                            new
                            {
                                baseCurrencyCode = shopMapping.BaseCurrencyCode,
                                tenderCode = "WEI",//XP//实付总金额
                                payAmount = order.OrderItem.TotalPrice2,
                                baseAmount = order.OrderItem.TotalPrice2,
                                excessAmount = 0.0,
                                //extendParameter=""
                            });
                if (isVouchers)
                {
                    salesTender.Add(new
                    {
                        baseCurrencyCode = shopMapping.BaseCurrencyCode,
                        tenderCode = "ZF",// :"FF",// "ZF",//XK//优惠总金额
                        payAmount = promotionPrice,//discounts,
                        baseAmount = promotionPrice,//discounts,
                        excessAmount = 0.0,
                        //extendParameter=""
                    });
                }
            }



            var sale_param = new
            {
                apiKey = KC_apiKey,//CRMINT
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
                    netAmount = isVouchers ? order.OrderItem.TotalPrice2 + discounts : order.OrderItem.TotalPrice2, //20230423 + discounts,
                    //extendParameter = "AT,K",
                    calculateVipBonus = "0"
                },
                salesItem = salesItems,
                salesTender = salesTender
            };

            var sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param);


            try
            {
                //var syncResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                //{
                //    MallID = 10008,// order.OrderItem.MallID,
                //    Method = "SalesTransaction",
                //    Args = new List<string> { sale_param_str }
                //});

                //if (syncResult.Data != null && syncResult.Data.Response != null)
                //{
                //    var salesResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SalesTransactionResponse>(syncResult.Data.Response);
                //    if (salesResponse.errorCode == 0 || salesResponse.errorCode == 67)
                //    {
                //        await AddSalesOrderSyncLog(order.OrderItem, "同步成功", true);
                //        return;
                //    }

                //}
                //await AddSalesOrderSyncLog(order.OrderItem, "同步失败_" + syncResult.Data.ExceptionMessage);

                TryManyTime(async () =>
                {
                    return await XAJAHSalesTransaction(order.OrderItem.MallID, sale_param_str, order.OrderItem);
                }, 3, 1);
            }
            catch (Exception ex)
            {
                await AddSalesOrderSyncLog(order.OrderItem, "同步失败_" + ex.Message);
                return;
            }
        }

        public static async Task SyncOrdersToCRM(ReturnOrderSModel order, bool productNo = false)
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
            PayMap payMap = null;
            var KC_PayTypeMap = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "KC_PayTypeMap",
                MallID = order.ReturnOrderItem.MallID,
            });
            if (KC_PayTypeMap.Code == 1 && KC_PayTypeMap.Data != null)
            {
                payMap = Newtonsoft.Json.JsonConvert.DeserializeObject<PayMap>(KC_PayTypeMap.Data.ConfigValue);
            }
            bool isVouchers = false; //是否为代金券，特殊处理优惠金额
            decimal promotionPrice = 0;
            if (order.OrderPromotionDetailItems != null && order.OrderPromotionDetailItems.Count > 0)
            {
                foreach (var promotionItem in order.OrderPromotionDetailItems)
                {
                    if (promotionItem.PromotionItems != null && promotionItem.PromotionItems.Count > 0)
                    {
                        foreach (var item in promotionItem.PromotionItems)
                        {
                            if (payMap != null && payMap.Voucher.Contains((int)item.Type) || (item.Type == PromotionType.Vouchers))
                            {
                                isVouchers = true;
                                promotionPrice += item.BackPromotionPrice;
                            }
                        }
                    }
                }
            }


            var salesItems = new List<object>();
            decimal totalAmount = 0;
            order.ReturnOrderDetailList.ForEach(e =>
            {
                totalAmount += (decimal)e.BackPrice;
                salesItems.Add(new
                {
                    salesLineNumber = order.ReturnOrderDetailList.IndexOf(e) + 1,
                    //salesman = new List<string> { "" },
                    itemCode = productNo ? e.ProductSpecCode : shopMapping.ItemCode,
                    itemOrgId = shopMapping.ItemOrgId,
                    itemLotNum = "*",
                    serialNumber = "",
                    inventoryType = 0,
                    qty = -e.BackQuantity,
                    itemDiscountLess = 0,//0,//2023.04.19 优惠金额传入itemDiscountLess
                    totalDiscountLess = 0,
                    netAmount = -(decimal)e.BackPrice - promotionPrice, //20230423 - totalAmount,
                                                                        //salesItemRemark = "",
                                                                        //extendParameter = ""
                });
            });
            //salesItems.Add(new
            //{
            //    salesLineNumber = 1,
            //    //salesman = new List<string> { "" },
            //    itemCode = productNo ? order.ReturnOrderDetailList.FirstOrDefault().ProductSpecCode : shopMapping.ItemCode,
            //    itemOrgId = shopMapping.ItemOrgId,
            //    itemLotNum = "*",
            //    serialNumber = "",
            //    inventoryType = 0,
            //    qty = -order.ReturnOrderDetailList.Sum(e => e.BackQuantity),
            //    itemDiscountLess = isVouchers ? 0 : -(totalAmount - refundAmount),//0,//2023.04.19 优惠金额传入itemDiscountLess
            //    totalDiscountLess = 0,
            //    netAmount = isVouchers ? -totalAmount : -refundAmount, //20230423 - totalAmount,
            //    //salesItemRemark = "",
            //    //extendParameter = ""
            //});

            var configExt = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "KC_apiKey",
                MallID = order.ReturnOrderItem.MallID,
            });
            string KC_apiKey = "STANDARD";
            if (configExt.Code == 1 && configExt.Data != null)
            {
                KC_apiKey = configExt.Data.ConfigValue;
            }
            List<object> salesTender = new List<object>();
            if (payMap != null)
            {
                salesTender.Add(new
                {
                    baseCurrencyCode = shopMapping.BaseCurrencyCode,
                    tenderCode = payMap.PayTypeMap[order.ReturnOrderItem.PayType],//XP//实付总金额
                    payAmount = -totalAmount,
                    baseAmount = -totalAmount,
                    excessAmount = 0.0,
                    //extendParameter=""
                });
                if (isVouchers)
                {
                    salesTender.Add(new
                    {
                        baseCurrencyCode = shopMapping.BaseCurrencyCode,
                        tenderCode = payMap.PayTypeMap[-1],// :"FF",// "ZF",//XK//优惠总金额
                        payAmount = (double)-promotionPrice,//-(totalAmount - refundAmount),//代金券，退回优惠金额
                        baseAmount = (double)-promotionPrice,//-(totalAmount - refundAmount),
                        excessAmount = 0.0,
                        //extendParameter=""
                    });
                }
            }
            else
            {
                salesTender.Add(new
                {
                    baseCurrencyCode = shopMapping.BaseCurrencyCode,
                    tenderCode = "WEI",//XP//实付总金额
                    payAmount = -totalAmount,
                    baseAmount = -totalAmount,
                    excessAmount = 0.0,
                    //extendParameter=""
                });
                if (isVouchers)
                {
                    salesTender.Add(new
                    {
                        baseCurrencyCode = shopMapping.BaseCurrencyCode,
                        tenderCode = "ZF",// "FF",//"ZF",//XK//优惠总金额
                        payAmount = (double)-promotionPrice,//-(totalAmount - refundAmount),//代金券，退回优惠金额
                        baseAmount = (double)-promotionPrice,//-(totalAmount - refundAmount),
                        excessAmount = 0.0,
                        //extendParameter=""
                    });
                }
            }


            var sale_param = new
            {
                apiKey = KC_apiKey,//CRMINT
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
                    netAmount = isVouchers ? -totalAmount - promotionPrice : -totalAmount, //20230423 - totalAmount,
                    //extendParameter = "AT,K",
                    calculateVipBonus = "0"
                },
                salesItem = salesItems,
                salesTender = salesTender
            };
            var sale_param_str = Newtonsoft.Json.JsonConvert.SerializeObject(sale_param);

            try
            {
                //var syncResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
                //{
                //    MallID = order.ReturnOrderItem.MallID,
                //    Method = "SalesTransaction",
                //    Args = new List<string> { sale_param_str }
                //});
                //if (!syncResult.Data.IsSuccess)
                //{
                //    await AddSalesOrderSyncLog(orderLog, "同步失败_" + syncResult.Data.ExceptionMessage);
                //    return;
                //}
                //await AddSalesOrderSyncLog(orderLog, "同步成功", true);

                TryManyTime(async () =>
                {
                    return await XAJAHSalesTransaction(order.ReturnOrderItem.MallID, sale_param_str, orderLog);
                }, 3, 1);

            }
            catch (Exception ex)
            {
                await AddSalesOrderSyncLog(orderLog, "同步失败_" + ex.Message);
                return;
            }
        }
        #endregion

        private static void TryManyTime(Func<Task<bool>> func, int times = 1, int second = 3)
        {
            Task.Run(async () =>
            {
                bool flag = false;
                for (int i = 0; i < times && flag == false; i++)
                {
                    await Task.Delay(i * second * 1000);
                    flag = await func();
                };
            }).GetAwaiter();
        }

        private static async Task<bool> XAJAHSalesTransaction(long mallID, string sale_param_str, ShoppingMall.ContractModel.ShoppingService.Order.OrderItem orderItem)
        {
            var syncResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = mallID,// order.OrderItem.MallID,
                Method = "SalesTransaction",
                Args = new List<string> { sale_param_str }
            });
            if (syncResult.Code==1&& syncResult.Data != null && syncResult.Data.Response != null)
            {
                try
                {
                    var salesResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SalesTransactionResponse>(syncResult.Data.Response);
                    if (salesResponse.errorCode == 0 || salesResponse.errorCode == 67)
                    {
                        await AddSalesOrderSyncLog(orderItem, "同步成功", true);
                        return true;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            await AddSalesOrderSyncLog(orderItem, "同步失败_" + syncResult.Data.ExceptionMessage);
            return false;
        }

    }

    public class PayMap
    {
        public Dictionary<int, string> PayTypeMap { get; set; }
        public List<int> Voucher { get; set; }
    }
}
