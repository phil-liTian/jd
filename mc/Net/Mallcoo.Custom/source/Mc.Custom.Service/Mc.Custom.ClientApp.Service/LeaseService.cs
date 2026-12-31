using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.Lease;
using MongoDB.Repository;
using Mc.Custom.ClientApp.Repository.Lease;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.ClientApp.Service.ContractModel;
using MongoDB.Driver;
using Mc.Custom.ClientApp.Repository;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Client;
using Raven.Rpc.IContractModel;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Custom.Code;
using Mc.Custom.ClientApp.Repository.Logs;
using RabbitMQ.Client.Framing.Impl;
using ShoppingMall.ContractModel;
using System.Security.Cryptography;
using System.Net.Http;
using System.Net;
using System.IO;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Formula.Functions;
using static System.Net.WebRequestMethods;
using Raven.Message.RabbitMQ.Abstract;
using Mc.Custom.ClientApp.Service.MQ;
using MallCoo.CustomApi.M.ContractModel.Model.JYWY;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 物品租借服务
    /// </summary>
    public class LeaseService
    {
        private static LeaseConfigRepo leaseConfigRepo => RepositoryContainer.Resolve<LeaseConfigRepo>();

        private static LeaseItemInfoRepo leaseItemInfoRepo => RepositoryContainer.Resolve<LeaseItemInfoRepo>();

        private static LeaseOrderRepo leaseOrderRepo => RepositoryContainer.Resolve<LeaseOrderRepo>();

        private static BookStatisticsRepo bookStatisticsRepo => RepositoryContainer.Resolve<BookStatisticsRepo>();

        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        private static ExceptionLogRepo exceptionLogRepo => RepositoryContainer.Resolve<ExceptionLogRepo>();

        const string service_updator = "定制站点服务";
        const long service_updatorID = 0;

        /// <summary>
        /// 租借配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<LeaseConfigResponse> GetLeaseConfig(LeaseConfigRequest request)
        {
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                return new LeaseConfigResponse
                {
                    Code = 0,
                    Message = "物品租借配置不存在"
                };
            }
            var configModel = Mc.Util.ModelConverter.ConvertObject<LeaseConfig, LeaseConfigModel>(config);
            if (config.IsOpenProtocol)
                configModel.LeaseProtocol = config.LeaseProtocol;
            else
                configModel.LeaseProtocol = null;
            // 查询服务电话
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code == 1)
            {
                configModel.ServiceTel = mallRes.Data.Telphone;
            }

            return new LeaseConfigResponse
            {
                Data = configModel
            };
        }


        public static async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RemandItem(LeaseOrder order)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            var config = await leaseConfigRepo.GetAsync(d => d.MallID == order.MallID);
            if (order == null)
            {
                result.Code = 0;
                result.Message = "订单不存在";
                return result;
            }
            //存在支付信息
            if (!string.IsNullOrEmpty(order.PayOrderID))
            {
                //退款
                order.Status = LeaseOrderStatus.Refunding;
                var refundOrderID = "ZJ_refund_" + order.OrderNo;
                order.refundOrderID = refundOrderID;
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.Amount,
                    OperatorName = "自动退还押金",
                    OperatorUserId = 0,
                    OrderNo = order.PayOrderID,
                    RefundDes = "订单完成,退还押金",
                    RefundNo = refundOrderID
                });

                order.Log("C端", "确认归还，订单状态变更为:退款中", 0, "自动退还押金");

                if (refundRes.Code == 1)
                {
                    order.RemandTime = DateTime.Now;
                    await leaseOrderRepo.Refund(order);
                }
                else
                {
                    order.Status = LeaseOrderStatus.RefundFailed;
                    order.Log("C端", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", 0, "自动退还押金");
                    await leaseOrderRepo.RefundFaild(order);
                    //发送归还退押金通知
                    if (!string.IsNullOrWhiteSpace(order.PayOrderID))
                    {
                        SendMessage(config, order, LeaseRemindType.Remand);
                    }
                    result.Code = 0;
                    result.Message = refundRes.Message;
                    return result;

                }

            }
            else if (config.IsOnlyReservation == false && order.Amount == 0)
            {
                order.Log("C端", "确认归还，订单状态变更为:已完成", 0, "0押金");
                await leaseOrderRepo.UpdateOneAsync(d => d.ID == order.ID,
                    LeaseOrderRepo.Update
                    .Set(d => d.Status, LeaseOrderStatus.Success)
                    .Set(d => d.Logs, order.Logs)
                    );
            }
            else
            {
                order.Status = LeaseOrderStatus.Success;
                order.Log("C端", "确认归还，订单状态变更为:已完成", 0, "自动退还押金");
            }
            //发送归还退押金通知
            if (!string.IsNullOrWhiteSpace(order.PayOrderID))
            {
                SendMessage(config, order, LeaseRemindType.Remand);
            }
            result.Code = 1;
            return result;
        }



        public static async Task RemandByOrderNoAsync(LeaseOrder entity)
        {
            var now = DateTime.Now;
            entity.RemandTime = now;
            entity.UpdateTime = now;
            await leaseOrderRepo.UpdateOneAsync(LeaseOrderRepo.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.RemandTime, entity.RemandTime)
                .Set(o => o.refundOrderID, entity.refundOrderID)
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Set(o => o.Logs, entity.Logs)
                );
        }

        public static async Task<PayLeaseItemInfoResponse> GetPayLeaseItemInfo(GetPayLeaseInfoRequest request, long uid)
        {
            var model = new PayLeaseItemInfoModel();
            var orderInfo = await leaseOrderRepo.GetAsync(d => d.OrderNo == request.OrderNo);
            if (orderInfo == null)
            {
                return new PayLeaseItemInfoResponse { Code = -2, Message = "当前订单状态异常" };
            }
            if (orderInfo.Status != LeaseOrderStatus.WaitRemand && orderInfo.Status != LeaseOrderStatus.TimeOutWaitRemand && orderInfo.Status != LeaseOrderStatus.WaitUFPay)
            {
                return new PayLeaseItemInfoResponse { Code = -2, Message = "当前订单状态异常" };

            }

            //验证该笔订单是否有支付中订单
            if (orderInfo.UFPayOrderID != null && orderInfo.UFAmount > 0 && orderInfo.UFStatus == LeaseOrderStatus.WaitPay)
            {
                var ufOrderResult = PayService.Instance.OrderStateQuery(new OrderQueryRequest
                {
                    MallId = orderInfo.MallID,
                    OrderNo = orderInfo.UFOrderNo
                });
                if (ufOrderResult.Code == 1 && ufOrderResult.Data != null && (ufOrderResult.Data.PayOrderState == PayCenter.Enum.PayState.Paying || ufOrderResult.Data.PayOrderState == PayCenter.Enum.PayState.Watting))
                {
                    //当前订单有未完成支付单；
                    model.UFStatus = LeaseOrderStatus.WaitPay;
                    model.PayOrderID = orderInfo.UFPayOrderID;
                    return new PayLeaseItemInfoResponse { Code = 1, Data = model, Message = "当前订单有未完成支付单" };
                }
            }

            var leaseItemInfo = await leaseItemInfoRepo.GetAsync(d => d.ID == orderInfo.LID);
            var globalConfig = await leaseConfigRepo.GetAsync(d => d.MallID == request.MallID);
            var userBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusAsync(new BonusGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (userBonus.Code == 1)
                model.TotleBonus = userBonus.Data.TotleBonus;

            model.ServiceCharge = orderInfo.ServiceCharge;// leaseItemInfo.ServiceCharge;//2022.4.15 使用费 使用订单里面的；订单中储存的就是当前卡级的费用标准；
            model.BonusExchange = globalConfig.BonusExchange;
            model.LID = leaseItemInfo.ID;
            model.UseEndTime = DateTime.Now;
            model.UseStartTime = orderInfo.LeaseTime.Value;
            model.UseTime = Convert.ToDecimal(Math.Round((model.UseEndTime - model.UseStartTime).TotalHours, 2));
            model.IsOpenBonusExchange = leaseItemInfo.IsOpenBonusExchange;
            model.Amount = orderInfo.Amount;// leaseItemInfo.Amount;//2022.4.15 押金金额
            model.Num = orderInfo.Num;
            model.Status = orderInfo.Status;
            model.LName = leaseItemInfo.Name;
            model.LImage = leaseItemInfo.Image;
            model.OrderNo = orderInfo.OrderNo;
            model.ReceivekAddress = orderInfo.ReceivekAddress;
            model.RemandLimitTime = orderInfo.RemandLimitTime;
            model.ItemRemark = leaseItemInfo.ItemRemark;
            if (leaseItemInfo.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
            {
                model.RemandLimitTime = orderInfo.LeaseTime.Value.Date + leaseItemInfo.LeaseTimeLimit;
            }
            else if (leaseItemInfo.DateLimitType == LeaseDateLimitType.EffectiveTime)
            {
                model.RemandLimitTime = orderInfo.LeaseTime.Value + leaseItemInfo.LeaseTimeLimit; ;
            }
            model.LeaseTime = orderInfo.LeaseTime;
            model.CreateTime = orderInfo.CreateTime;
            model.PayTime = orderInfo.PayTime;
            model.OverTimeMoneyLimit = orderInfo.OverTimeMoneyLimit;


            if (model.ServiceCharge.ServiceType == ServiceChargeEnum.Time)
            {
                var usetime = Convert.ToDecimal((model.UseEndTime - model.UseStartTime).TotalMinutes / 30.0);
                model.UseMoney = Math.Round(usetime * model.ServiceCharge.Money, 2);
            }
            else
            {
                model.UseMoney = Math.Round(model.ServiceCharge.Money, 2);
            }
            //TODO::判断超时
            if (DateTime.Now > orderInfo.RemandLimitTime)
            {
                var b = Convert.ToDecimal((model.UseEndTime - orderInfo.RemandLimitTime.Value).TotalMinutes / 30.0);
                if (b <= 1M)
                    model.OverTime = decimal.Floor(b);
                else
                    model.OverTime = decimal.Ceiling(b);
                model.OverMoney = Math.Round(model.OverTime * leaseItemInfo.OverTimeMoney, 2);
                if (orderInfo.OverTimeMoneyLimit.HasValue && model.OverMoney > orderInfo.OverTimeMoneyLimit.Value)
                {
                    model.OverMoney = orderInfo.OverTimeMoneyLimit.Value;
                }
                //model.OverTime = model.OverTime / 2;
                model.OverTime = Convert.ToDecimal(Math.Round((model.UseEndTime - model.RemandLimitTime.Value).TotalHours, 2));
            }
            model.OverTimeMoney = leaseItemInfo.OverTimeMoney;//增加 超时费单价

            //model.AvailableMoney = Convert.ToDecimal(Convert.ToInt32(model.TotleBonus / model.BonusExchange));
            //model.AvailableBonus = Convert.ToDouble(model.AvailableMoney * model.BonusExchange);
            var totalMoney = model.UseMoney + model.OverMoney;
            if (model.BonusExchange > 0 && leaseItemInfo.IsOpenBonusExchange && totalMoney * model.BonusExchange > Convert.ToDecimal(model.TotleBonus))
            {
                model.AvailableBonus = Convert.ToInt32(model.TotleBonus) / model.BonusExchange * model.BonusExchange;
            }
            else if (model.BonusExchange > 0 && leaseItemInfo.IsOpenBonusExchange)
            {
                model.AvailableBonus = Math.Floor(Convert.ToDouble(totalMoney * model.BonusExchange));
            }

            if (model.BonusExchange > 0 && leaseItemInfo.IsOpenBonusExchange)
            {
                if (totalMoney * model.BonusExchange > Convert.ToDecimal(model.TotleBonus))
                {
                    model.TotalUseBonus = Convert.ToInt32(model.TotleBonus) / model.BonusExchange * model.BonusExchange;
                    model.TotalUseMoney = totalMoney - Convert.ToInt32(model.TotalUseBonus / model.BonusExchange);//总费用-抵扣费用=剩余缴纳费用
                }
                else
                {
                    model.TotalUseBonus = Convert.ToInt32(Math.Floor(totalMoney * model.BonusExchange));
                    model.TotalUseMoney = 0;
                }
            }
            model.TotalMoney = totalMoney;
            return new PayLeaseItemInfoResponse { Data = model };

        }

        /// <summary>
        /// 预约
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<BookLeaseModel>> BookLease(BookLeaseRequest request, long uid)
        {
            var res = new ContractModel.ResponseModel<BookLeaseModel>();
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                res.Code = 0;
                res.Message = "物品租借配置不存在";
                return res;
            }
            // 会员验证
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardRes.Code != 1)
            {
                res.Code = cardRes.Code;
                res.Message = cardRes.Message;
                return res;
            }
            //租借校验卡级
            var item = await leaseItemInfoRepo.GetAsync(d =>d.MallID == request.MallID && d.ID == request.LID);
            if(item == null){
                res.Code = 0;
                res.Message = "租借物品不存在";
                return res;
			}
			if (item.IsOpenMemberCardConfig)
            {
                bool IsForVIP = item.MemberCardConfigList.Exists(d => d.ID == cardRes.Data.CardTypeID.Value);
                if (!IsForVIP)
                {
                    res.Code = 0;
                    res.Message = "会员专享当前卡级不符";
                    return res;
                }
            }

            // 库存扣减及校验
            var leaseItem = await leaseItemInfoRepo.DecInventory(request.LID, request.Count, request.AddressId);
            if (leaseItem == null)
            {
                res.Code = 0;
                res.Message = "库存不足";
                return res;
            }
            // 时间校验
            if (leaseItem.LeaseDateLimit == LeaseDateLimit.today && leaseItem.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
            {
                if (DateTime.Now.AddMinutes(leaseItem.LeaseTimeLimitNear).TimeOfDay > leaseItem.LeaseTimeLimit)
                {
                    //库存归还
                    var address = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
                    await leaseItemInfoRepo.IncInventory(request.LID, request.Count, address);

                    res.Code = 0;
                    res.Message = $"租借到期前{(decimal)leaseItem.LeaseTimeLimitNear / 60}小时内不再出借";
                    return res;
                }
            }
            //记录是否更新租借总数
            bool IsUpdateBookCount = false;
            if (config.LeaseCountLimit > 0)
            {
                if (request.Count > config.LeaseCountLimit)
                {
                    //库存归还
                    var address = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
                    await leaseItemInfoRepo.IncInventory(request.LID, request.Count, address);

                    res.Code = 0;
                    res.Message = $"租借数量已超过单人可租借数{config.LeaseCountLimit}个";
                    return res;
                }
                var bookStatistics = await bookStatisticsRepo.UpdateAllBookCount(request.MallID, uid, request.Count, config.LeaseCountLimit);
                if (bookStatistics == null)
                {
                    //库存归还
                    var address = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
                    await leaseItemInfoRepo.IncInventory(request.LID, request.Count, address);

                    res.Code = 0;
                    res.Message = $"已超过单人可租借物品总数：{config.LeaseCountLimit}个";
                    return res;
                }
                IsUpdateBookCount = true;
            }
            // 租借数量限制
            if (leaseItem.LeaseLimit > 0)
            {
                if (request.Count > leaseItem.LeaseLimit)
                {
                    //库存归还
                    var address = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
                    await leaseItemInfoRepo.IncInventory(request.LID, request.Count, address);
                    if (IsUpdateBookCount)
                    {
                        //还原 租借记录表，租借总数
                        await bookStatisticsRepo.UpdateAllBookCount(request.MallID, uid, -request.Count);
                    }

                    res.Code = 0;
                    res.Message = $"租借数量已超过单人租借数{leaseItem.LeaseLimit}个";
                    return res;
                }
                var bookStatistics = await bookStatisticsRepo.UpdateBookCount(request.MallID, request.LID, uid, request.Count, leaseItem.LeaseLimit);
                if (bookStatistics == null)
                {
                    //库存归还
                    var address = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
                    await leaseItemInfoRepo.IncInventory(request.LID, request.Count, address);
                    if (IsUpdateBookCount)
                    {
                        //还原 租借记录表，租借总数
                        await bookStatisticsRepo.UpdateAllBookCount(request.MallID, uid, -request.Count);
                    }
                    res.Code = 0;
                    res.Message = $"已超过单人重复租借数{leaseItem.LeaseLimit}个";
                    return res;
                }
            }
            //增加租借费用、积分是否可抵扣


            #region 创建订单
            //根据卡级 获取对应的押金及使用费信息 //2022.4.15
            double levelAmount = leaseItem.Amount;

            if (leaseItem.CardLevelAmountList.Count > 0)
            {
                foreach (var amountInfo in leaseItem.CardLevelAmountList)
                {
                    if (amountInfo.CardID == cardRes.Data.CardTypeID.Value)
                    {
                        levelAmount = amountInfo.Money;
                    }
                }
            }
            var levelServiceCharge = leaseItem.ServiceCharge;
            if (leaseItem.ServiceCharge != null && leaseItem.ServiceCharge.CardLevelMoneyList.Count > 0)
            {
                foreach (var moneyInfo in leaseItem.ServiceCharge.CardLevelMoneyList)
                {
                    if (moneyInfo.CardID == cardRes.Data.CardTypeID.Value)
                    {
                        levelServiceCharge.Money = (decimal)moneyInfo.Money;
                    }
                }
            }

            // 生成订单号
            var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("LeaseOrder", "OrderNo", request.MallID);
            // 生成订单
            var leaseOrder = new LeaseOrder
            {
                Amount = levelAmount,//leaseItem.Amount,//2022.4.15
                CardNo = cardRes.Data.CardNo,
                CreateTime = DateTime.Now,
                LID = request.LID,
                LName = leaseItem.Name,
                MallID = request.MallID,
                Mobile = cardRes.Data.Mobile,
                Num = request.Count,
                OrderNo = "ZJ" + orderNo,
                UID = uid,
                ReservationTime = DateTime.Now,
                //LeaseTime = DateTime.Now.AddHours(config.DeliveryDeadline),
                //RemandTime = DateTime.Today.AddDays((int)leaseItem.LeaseDateLimit).AddHours(leaseItem.LeaseTimeLimit.Hours).AddHours(leaseItem.LeaseTimeLimit.Minutes),
                PayType = Mall.Enum.PayType.NoSelect,

                LeaseTimeLimit = leaseItem.LeaseTimeLimit,
                LeaseTimeLimitNear = leaseItem.LeaseTimeLimitNear,
                DateLimitType = leaseItem.DateLimitType,//租借期限类型
                UpdateTime = DateTime.Now,
                IsOpenBonusExchange = leaseItem.IsOpenBonusExchange,
                ServiceCharge = levelServiceCharge,// leaseItem.ServiceCharge,//2022.4.15
                OverTimeMoney = leaseItem.OverTimeMoney,
                OverTimeMoneyLimit = leaseItem.OverTimeMoneyLimit,
                ReceivekAddress = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId)
            };
            if (leaseOrder.Amount == 0 && config.IsOnlyReservation == false)
            {
                leaseOrder.Status = LeaseOrderStatus.Reservation;
            }
            else
            {
                leaseOrder.Status = config.IsOnlyReservation ? LeaseOrderStatus.Reservation : LeaseOrderStatus.WaitPay;
            }
            if (config.IsOnlyReservation == true)
            {
                //计算限制归还时间
                if (leaseItem.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
                {
                    leaseOrder.RemandLimitTime = leaseOrder.ReservationTime.Value.Date + leaseOrder.LeaseTimeLimit;
                }
                else if (leaseItem.DateLimitType == LeaseDateLimitType.EffectiveTime)
                {
                    leaseOrder.RemandLimitTime = leaseOrder.ReservationTime.Value + leaseOrder.LeaseTimeLimit;
                }
            }
            await leaseOrderRepo.InsertAsync(leaseOrder);
            var logs = new List<LeaseOrderRecordLog> {
                new LeaseOrderRecordLog {
                    Operation = "业务系统 ---> 用户预约成功，成功创建物品租借订单",
                    UpdateTime = DateTime.Now,
                    Updator = cardRes.Data.UserName,
                    UpdatorID = uid
                }
            };
            #endregion

            #region 创建支付订单
            if (config.IsOnlyReservation == false && leaseOrder.Amount != 0)
            {
                var payOrder = new PayOrderRequest
                {
                    OrderNo = leaseOrder.OrderNo,
                    Amount = (decimal)leaseOrder.Amount,
                    MallId = request.MallID,
                    OrderDes = string.Format("物品租借-{0}", leaseItem.Name),
                    UserId = uid,
                    ExpireMintues = 20,//订单过期时间
                    PayTarget = 11,
                    ReturnUrl = request.CallbackUrl + leaseOrder.OrderNo,
                    CreateTime = DateTime.Now,
                    ExtendStr = "{\"物品\":\"租借押金-" + leaseOrder.OrderNo + "\",\"数量\":\"" + leaseOrder.Num + "\",\"押金\":\"" + leaseOrder.Amount + "元\"}",//详细
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    logs.Add(new LeaseOrderRecordLog
                    {
                        Operation = $"业务系统 ---> 创建支付中心支付单失败，{createPayOrder.Message},订单状态变更为:订单关闭",
                        UpdateTime = DateTime.Now,
                        Updator = cardRes.Data.UserName,
                        UpdatorID = uid
                    });

                    leaseOrder.Status = LeaseOrderStatus.Close;
                    // 还原库存
                    await RevertStock(config, leaseOrder, request.AddressId);

                    res.Code = createPayOrder.Code;
                    res.Message = createPayOrder.Message;
                    //return res;
                }
                else
                {
                    logs.Add(new LeaseOrderRecordLog
                    {
                        Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                        UpdateTime = DateTime.Now,
                        Updator = cardRes.Data.UserName,
                        UpdatorID = uid
                    });
                    leaseOrder.PayOrderID = createPayOrder.Data.PayOrderId;
                    leaseOrder.Status = LeaseOrderStatus.WaitPay;

                }
            }
            res.Data = new BookLeaseModel
            {
                OrderID = leaseOrder.ID,
                PayOrderID = leaseOrder.PayOrderID,
                Address = leaseOrder.ReceivekAddress != null && string.IsNullOrEmpty(leaseOrder.ReceivekAddress.Address) ? leaseOrder.ReceivekAddress.Address : config.Address,
                //TakeTime = leaseOrder.LeaseTime.Value,
                OrderNo = leaseOrder.OrderNo
            };
            #endregion
            var dbLeaseOrder = await leaseOrderRepo.FindOneAndUpdateAsync(x => x.ID == leaseOrder.ID, x => x.Set(u => u.PayOrderID, leaseOrder.PayOrderID)
                .Set(u => u.Status, leaseOrder.Status)
                .Set(u => u.Logs, logs));

            if (config.IsOnlyReservation == true || leaseOrder.Amount == 0)
            {
                //预约成功，发消息
                SendMessage(config, dbLeaseOrder, LeaseRemindType.WaitLend);
            }

            return res;
        }
        /// <summary>
        /// 支付使用费，超时费，积分抵扣
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<BookLeaseModel>> PayUseFee(PayUseFeeRequest request, long uid)
        {
            var res = new ContractModel.ResponseModel<BookLeaseModel>();
            if (string.IsNullOrEmpty(request.OrderNo) || string.IsNullOrEmpty(request.AddressId) || request.LID <= 0)
            {
                res.Code = -2;
                res.Message = "参数异常";
                return res;
            }
            var leaseOrder = await leaseOrderRepo.GetAsync(d => d.OrderNo == request.OrderNo);
            if (leaseOrder == null)
            {
                res.Code = 0;
                res.Message = "物品租借订单不存在";
                return res;
            }
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                res.Code = 0;
                res.Message = "物品租借配置不存在";
                return res;
            }
            // 会员验证
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardRes.Code != 1)
            {
                res.Code = cardRes.Code;
                res.Message = cardRes.Message;
                return res;
            }

            // 归库
            var addressInfo = config.AddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
            var leaseItem = await leaseItemInfoRepo.GetAsync(d => d.ID == request.LID);
            if (leaseItem == null)
            {
                res.Code = 0;
                res.Message = "归库失败";
                return res;
            }
            if (leaseItem.StockAddressList != null && leaseItem.StockAddressList.Any())
            {
                addressInfo = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
            }
            if (addressInfo == null)
            {
                res.Code = 0;
                res.Message = "归还点异常，归库失败";
                return res;
            }


            //验证该笔订单是否有支付中订单
            if (leaseOrder.UFPayOrderID != null && leaseOrder.UFAmount > 0)
            {
                var ufOrderResult = PayService.Instance.OrderStateQuery(new OrderQueryRequest
                {
                    MallId = leaseOrder.MallID,
                    OrderNo = leaseOrder.UFOrderNo
                });
                if (ufOrderResult.Code == 1 && ufOrderResult.Data != null && (ufOrderResult.Data.PayOrderState == PayCenter.Enum.PayState.Paying || ufOrderResult.Data.PayOrderState == PayCenter.Enum.PayState.Watting))
                {
                    //当前订单有未完成支付单；
                    res.Data = new BookLeaseModel
                    {
                        OrderID = leaseOrder.ID,
                        PayOrderID = leaseOrder.UFPayOrderID,
                        Address = addressInfo.Address,
                        //TakeTime = leaseOrder.LeaseTime.Value,
                        OrderNo = leaseOrder.UFOrderNo,
                        PaySuccess = leaseOrder.UFAmount == 0 ? 1 : 0
                    };
                    res.Message = "该笔订单已有未完成支付";
                    return res;
                }

                if (ufOrderResult.Code == 1 && ufOrderResult.Data != null && ufOrderResult.Data.PayOrderState == PayCenter.Enum.PayState.Closed)
                    leaseOrder.UFOrderNo = leaseOrder.UFOrderNo + Create4Code();

            }


            string ufOrderNo = "ZJU" + request.OrderNo.Substring(2) + Create4Code();//使用费 单号 + 随机数
            if (leaseOrder.UFPayOrderID != null && leaseOrder.UFAmount > 0)
            {
                ufOrderNo = leaseOrder.UFOrderNo;//更新UFOrderNo
            }
            double bonus2Money = 0;
            if (leaseItem.IsOpenBonusExchange && config.BonusExchange > 0 && request.UseBonus > 0)
            {
                bonus2Money = request.UseBonus / config.BonusExchange;
                var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    UserID = uid,
                    MallID = request.MallID,
                    RefID = ufOrderNo,
                    BonusAction = ClientUser.Enum.BonusAction.GoodsLease_Redu,
                    Bonus = -request.UseBonus,
                    BonusTime = DateTime.Now,
                    Cost = bonus2Money,
                    Reason = "租借积分抵扣",
                });
                if (bonusResult.Code != 1 && bonusResult.Code != 3)
                {
                    res.Code = bonusResult.Code;
                    res.Message = bonusResult.Message;
                    return res;
                }
            }
            //TODO  扣减积分

            #region 创建订单
            //2022.4.15

            // 生成订单号
            //var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("LeaseOrder", "UFOrderNo", request.MallID);
            leaseOrder.RemandAddress = addressInfo;
            leaseOrder.UFAmount = Math.Round(Convert.ToDouble(request.UseMoney + request.OverMoney) - bonus2Money, 2);
            leaseOrder.CardNo = cardRes.Data.CardNo;
            leaseOrder.UFOrderNo = ufOrderNo;
            leaseOrder.UFStatus = leaseOrder.UFAmount <= 0 ? LeaseOrderStatus.Success : LeaseOrderStatus.WaitPay;
            leaseOrder.IsOpenBonusExchange = leaseItem.IsOpenBonusExchange;

            leaseOrder.BonusExchange = config.BonusExchange;
            leaseOrder.UFUseBonus = request.UseBonus;//20230629 增加抵扣使用积分记录、UFOrderNo == refID 回滚积分；
            //leaseOrder.ServiceCharge = leaseItem.ServiceCharge; //2022.4.15 使用创建订单时候的，等级费用
            leaseOrder.Logs.Add(new LeaseOrderRecordLog
            {
                Operation = "业务系统 ---> 使用费订单创建成功",
                UpdateTime = DateTime.Now,
                Updator = cardRes.Data.UserName,
                UpdatorID = uid
            });
            //await leaseOrderRepo.InsertAsync(leaseOrder);
            #endregion

            #region 创建支付订单
            //判断使用费的支付单号

            if (leaseOrder.UFAmount > 0)
            {
                //if (leaseOrder.UFPayOrderID != null)
                //{
                //    var ufOrderResult = PayService.Instance.OrderStateQuery(new OrderQueryRequest
                //    {
                //        MallId = leaseOrder.MallID,
                //        OrderNo = leaseOrder.UFOrderNo
                //    });
                //    if (ufOrderResult.Code == 1 && ufOrderResult.Data != null && ufOrderResult.Data.PayOrderState == PayCenter.Enum.PayState.Closed)
                //        leaseOrder.UFOrderNo = leaseOrder.UFOrderNo + Create4Code();
                //}
                var payOrder = new PayOrderRequest
                {
                    OrderNo = leaseOrder.UFOrderNo,
                    Amount = (decimal)leaseOrder.UFAmount,
                    MallId = request.MallID,
                    OrderDes = string.Format("物品租借-{0}", leaseItem.Name),
                    UserId = uid,
                    ExpireMintues = 20,//订单过期时间
                    PayTarget = 23,
                    ReturnUrl = request.CallbackUrl + leaseOrder.UFOrderNo,
                    CreateTime = DateTime.Now,
                    ExtendStr = "{\"物品\":\"租借服务费-" + leaseOrder.UFOrderNo + "\",\"数量\":\"" + leaseOrder.Num + "\",\"费用\":\"" + leaseOrder.UFAmount + "元\"}",//详细
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建支付中心支付单
                    leaseOrder.Logs.Add(new LeaseOrderRecordLog
                    {
                        Operation = $"业务系统 ---> 创建使用费支付单失败，{createPayOrder.Message},订单状态变更为:订单关闭",
                        UpdateTime = DateTime.Now,
                        Updator = cardRes.Data.UserName,
                        UpdatorID = uid
                    });

                    //退 - 抵扣积分
                    if (leaseOrder.IsOpenBonusExchange && leaseOrder.UFUseBonus.HasValue && leaseOrder.UFUseBonus.Value > 0)
                    {
                        leaseOrder.Logs.Add(new LeaseOrderRecordLog
                        {
                            Operation = $"业务系统 ---> 创建使用费支付单失败，退还抵扣积分",
                            UpdateTime = DateTime.Now,
                            Updator = cardRes.Data.UserName,
                            UpdatorID = uid
                        });

                        var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest
                        {
                            UserID = uid,
                            MallID = request.MallID,
                            RefID = leaseOrder.UFOrderNo,// ufOrderNo,
                            BonusAction = ClientUser.Enum.BonusAction.GoodsLease_Redu,
                            Bonus = leaseOrder.UFUseBonus.Value,
                            RollBackRefID = leaseOrder.UFOrderNo + "_Revoke"
                        });
                        if (bonusResult.Code == 1)
                        {
                            leaseOrder.Logs.Add(new LeaseOrderRecordLog
                            {
                                Operation = $"业务系统 ---> 创建使用费支付单失败，已抵扣积分回滚成功",
                                UpdateTime = DateTime.Now,
                                Updator = cardRes.Data.UserName,
                                UpdatorID = uid
                            });
                        }
                        else
                        {
                            leaseOrder.Logs.Add(new LeaseOrderRecordLog
                            {
                                Operation = $"业务系统 ---> 创建使用费支付单失败，积分回滚失败",
                                UpdateTime = DateTime.Now,
                                Updator = cardRes.Data.UserName,
                                UpdatorID = uid
                            });
                        }
                    }

                    leaseOrder.UFStatus = LeaseOrderStatus.Close;
                    res.Code = createPayOrder.Code;
                    res.Message = createPayOrder.Message;
                    //return res;
                }
                else
                {
                    leaseOrder.Logs.Add(new LeaseOrderRecordLog
                    {
                        Operation = "业务系统 ---> 使用费支付单，订单状态变更为:待支付",
                        UpdateTime = DateTime.Now,
                        Updator = cardRes.Data.UserName,
                        UpdatorID = uid
                    });
                    leaseOrder.UFPayOrderID = createPayOrder.Data.PayOrderId;
                    leaseOrder.UFStatus = LeaseOrderStatus.WaitPay;
                    leaseOrder.UFCreateTime = DateTime.Now;
                }
            }
            //var addressObj = leaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == request.AddressId);
            res.Data = new BookLeaseModel
            {
                OrderID = leaseOrder.ID,
                PayOrderID = leaseOrder.UFPayOrderID,
                Address = addressInfo.Address,
                //TakeTime = leaseOrder.LeaseTime.Value,
                OrderNo = leaseOrder.UFOrderNo,
                PaySuccess = leaseOrder.UFAmount <= 0 ? 1 : 0
            };
            #endregion
            if (leaseOrder.UFAmount <= 0)
            {

                //todo 物品租借归还成功事件
                LeaseOrderSuccessNotification(leaseOrder);


                leaseOrder.Status = LeaseOrderStatus.Success;
                //await leaseItemInfoRepo.IncInventory(leaseOrder.LID, 1, leaseOrder.RemandAddress);
                await RevertStock(config, leaseOrder, leaseOrder.RemandAddress.AddressId);

            }
            await leaseOrderRepo.FindOneAndUpdateAsync(x => x.ID == leaseOrder.ID, x => x
            .Set(u => u.UFPayOrderID, leaseOrder.UFPayOrderID)
                //.Set(u => u.UFStatus, leaseOrder.UFStatus)
                .Set(u => u.UFOrderNo, leaseOrder.UFOrderNo)
                .Set(u => u.UFAmount, leaseOrder.UFAmount)
                .Set(u => u.UFStatus, leaseOrder.UFStatus)
                .Set(u => u.UFUseBonus, leaseOrder.UFUseBonus)
                .Set(u => u.BonusExchange, leaseOrder.BonusExchange)
                .Set(u => u.IsOpenBonusExchange, leaseOrder.IsOpenBonusExchange)
                .Set(u => u.UFCreateTime, leaseOrder.UFCreateTime)
                .Set(u => u.RemandAddress, leaseOrder.RemandAddress)
                .Set(u => u.Status, leaseOrder.Status)
                .Set(u => u.Logs, leaseOrder.Logs));
            if (leaseOrder.UFAmount <= 0)
                await RemandItem(leaseOrder);

            return res;
        }
        private static string Create4Code()
        {
            Random rNum = new Random();//随机生成类
            string code = null;
            for (int i = 0; i < 4; i++)
            {
                code += rNum.Next(0, 9).ToString();

            }
            return code;
        }
        /// <summary>
        /// 恢复库存
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task RevertStock(LeaseConfig config, LeaseOrder order, string addressId)
        {
            //var address = config.AddressList.FirstOrDefault(d => d.AddressId == addressId);
            //查 租借物品
            var dbLeaseItem = await leaseItemInfoRepo.GetAsync(x => x.MallID == order.MallID && x.ID == order.LID);
            if (dbLeaseItem != null)
            {
                var address = dbLeaseItem.StockAddressList.FirstOrDefault(d => d.AddressId == addressId);
                var leaseItem = await leaseItemInfoRepo.IncInventory(order.LID, order.Num, address);
                // 租借数量限制
                if (dbLeaseItem.LeaseLimit > 0)
                {
                    await bookStatisticsRepo.UpdateBookCount(order.MallID, order.LID, order.UID, -order.Num);
                }
                if (config.LeaseCountLimit > 0)
                {
                    await bookStatisticsRepo.UpdateAllBookCount(order.MallID, order.UID, -order.Num);
                }
            }
        }

        /// <summary>
        /// 查询租借物品信息 ,2022.4.15 增加可查询全量物品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<LeaseItemsResponse> GetLeaseItems(LeaseItemsRequest request, long uid)
        {
            var res = new LeaseItemsResponse();

            //查用户信息 // 会员验证
            var cardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardResult.Code != 1)
            {
                res.Code = cardResult.Code;
                res.Message = cardResult.Message;
                return res;
            }

            var userCardTypeID = cardResult.Data.CardTypeID.Value;

            var filter = LeaseItemInfoRepo.Filter.Where(e => e.MallID == request.MallID && e.IsShow && e.Status == LeaseItemStatus.OnShelves);

            var items = new List<LeaseItemInfo>();
            if (request.PageIndex == 0)
            {
                var allList = await leaseItemInfoRepo.GetListAsync(filter, sort: LeaseItemInfoRepo.Sort.Descending(e => e.Rank).Descending(o => o.ID));
                items = allList;
            }
            else
            {
                var pageList = await leaseItemInfoRepo.GetListAsync(filter, sort: LeaseItemInfoRepo.Sort.Descending(e => e.Rank).Descending(o => o.ID), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
                items = pageList;
            }

            var LeaseItemsList = new List<LeaseItemModel>();
            var now = DateTime.Now;
            foreach (var item in items)
            {
                CardLevelCost cardLevelCost = null;
                if (item.CardLevelAmountList.Count > 0 && item.ServiceCharge != null && item.ServiceCharge.CardLevelMoneyList.Count > 0)
                {
                    foreach (var amount in item.CardLevelAmountList)
                    {
                        var money = item.ServiceCharge.CardLevelMoneyList.Where(x => x.CardID == amount.CardID).FirstOrDefault();
                        if (money != null)
                        {
                            if (amount.CardID == userCardTypeID)
                            {
                                var costModel = new CardLevelCost()
                                {
                                    CardID = amount.CardID,
                                    Title = amount.Title,
                                    Amount = amount.Money,
                                    Money = money.Money
                                };
                                cardLevelCost = costModel;
                            }
                        }
                    }
                }


                //已租借数量
                var count = await bookStatisticsRepo.getBoookCount(request.MallID, uid, item.ID);
                if (item.StockAddressList != null)
                    item.Inventory = item.StockAddressList.Sum(d => d.Count);
                var _model = new LeaseItemModel()
                {
                    ID = item.ID,
                    Amount = item.Amount,
                    Name = item.Name,
                    NearTime = ((decimal)item.LeaseTimeLimitNear / 60) + "",
                    Image = item.Image,
                    Inventory = item.Inventory,
                    LeaseDateLimit = (int)item.LeaseDateLimit,
                    LeaseTimeLimit = item.LeaseTimeLimit,
                    LeaseLimit = item.LeaseLimit,
                    count = count,
                    DateLimitType = item.DateLimitType,
                    LeaseTimeLimitEF = item.LeaseTimeLimit.TotalHours,
                    IsOpenMemberCardConfig = item.IsOpenMemberCardConfig,
                    IsOpenBonusExchange = item.IsOpenBonusExchange,
                    ServiceCharge = item.ServiceCharge,
                    StockAddressList = item.StockAddressList,
                    OverTimeMoney = item.OverTimeMoney,
                    OverTimeMoneyLimit = item.OverTimeMoneyLimit,
                };

                if (cardLevelCost != null)
                {
                    _model.Amount = cardLevelCost.Amount;
                    if (_model.ServiceCharge != null)
                    {
                        _model.ServiceCharge.Money = (decimal)cardLevelCost.Money;
                    }
                }

                LeaseItemsList.Add(_model);

                //当天归还的需额外判断
                if (0 == item.LeaseDateLimit)
                {
                    // 需求1: 固定时段当天，计算可租借时段提醒文案
                    // 例如：当天22:00到期，提前0.5小时关闭，显示"可租借时段：每日21:30前"
                    if (item.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
                    {
                        var closeTime = item.LeaseTimeLimit.Subtract(TimeSpan.FromMinutes(item.LeaseTimeLimitNear));
                        _model.RemindTip = $"可租借时段：每日{closeTime:hh\\:mm}前";
                    }

                    if (now.TimeOfDay >= item.LeaseTimeLimit)
                    {
                        _model.DisableLease = true;
                        _model.Status = LeaseItemModelStatus.OutLeaseTimeLimit;
                        continue;
                    }
                    if (now.AddMinutes(item.LeaseTimeLimitNear).TimeOfDay >= item.LeaseTimeLimit)
                    {
                        _model.DisableLease = true;
                        _model.Status = LeaseItemModelStatus.NearLeaseTimeLimit;
                        continue;
                    }
                }
                if (0 >= item.Inventory)
                {
                    _model.Status = LeaseItemModelStatus.NoInventory;
                    // 需求2: 库存为0时显示"已租完"
                    _model.RemindTip = "已租完";
                    _model.DisableLease = true;
                    continue;
                }
                if (count >= item.LeaseLimit)
                {
                    _model.Status = LeaseItemModelStatus.ReachLeaseLimit;
                    // 需求3: 达到租借上限时显示"该物品租借次数已达上限（X/X）"
                    _model.RemindTip = $"该物品租借次数已达上限（{count}/{item.LeaseLimit}）";
                    _model.DisableLease = true;
                    continue;
                }
            }
            return new LeaseItemsResponse
            {
                Data = LeaseItemsList
            };
        }

        /// <summary>
        /// 查询租借物品信息（支持物品ID列表过滤）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<LeaseItemsResponse> GetLeaseItemsByUID(LeaseItemsByUIDRequest request, long uid)
        {
            var res = new LeaseItemsResponse();

            //查用户信息 // 会员验证
            var cardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardResult.Code != 1)
            {
                res.Code = cardResult.Code;
                res.Message = cardResult.Message;
                return res;
            }

            var userCardTypeID = cardResult.Data.CardTypeID.Value;

            var filter = LeaseItemInfoRepo.Filter.Where(e => e.MallID == request.MallID && e.IsShow && e.Status == LeaseItemStatus.OnShelves);

            // 如果指定了物品ID列表，添加过滤条件
            if (request.ItemIDs != null && request.ItemIDs.Count > 0)
            {
                filter = filter & Builders<LeaseItemInfo>.Filter.In(e => e.ID, request.ItemIDs);
            }

            var items = new List<LeaseItemInfo>();
            if (request.PageIndex == 0)
            {
                var allList = await leaseItemInfoRepo.GetListAsync(filter, sort: LeaseItemInfoRepo.Sort.Descending(e => e.Rank).Descending(o => o.ID));
                items = allList;
            }
            else
            {
                var pageList = await leaseItemInfoRepo.GetListAsync(filter, sort: LeaseItemInfoRepo.Sort.Descending(e => e.Rank).Descending(o => o.ID), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
                items = pageList;
            }

            var LeaseItemsList = new List<LeaseItemModel>();
            var now = DateTime.Now;
            foreach (var item in items)
            {
                CardLevelCost cardLevelCost = null;
                if (item.CardLevelAmountList.Count > 0 && item.ServiceCharge != null && item.ServiceCharge.CardLevelMoneyList.Count > 0)
                {
                    foreach (var amount in item.CardLevelAmountList)
                    {
                        var money = item.ServiceCharge.CardLevelMoneyList.Where(x => x.CardID == amount.CardID).FirstOrDefault();
                        if (money != null)
                        {
                            if (amount.CardID == userCardTypeID)
                            {
                                var costModel = new CardLevelCost()
                                {
                                    CardID = amount.CardID,
                                    Title = amount.Title,
                                    Amount = amount.Money,
                                    Money = money.Money
                                };
                                cardLevelCost = costModel;
                            }
                        }
                    }
                }


                //已租借数量
                var count = await bookStatisticsRepo.getBoookCount(request.MallID, uid, item.ID);
                if (item.StockAddressList != null)
                    item.Inventory = item.StockAddressList.Sum(d => d.Count);
                var _model = new LeaseItemModel()
                {
                    ID = item.ID,
                    Amount = item.Amount,
                    Name = item.Name,
                    NearTime = ((decimal)item.LeaseTimeLimitNear / 60) + "",
                    Image = item.Image,
                    Inventory = item.Inventory,
                    LeaseDateLimit = (int)item.LeaseDateLimit,
                    LeaseTimeLimit = item.LeaseTimeLimit,
                    LeaseLimit = item.LeaseLimit,
                    count = count,
                    DateLimitType = item.DateLimitType,
                    LeaseTimeLimitEF = item.LeaseTimeLimit.TotalHours,
                    IsOpenMemberCardConfig = item.IsOpenMemberCardConfig,
                    IsOpenBonusExchange = item.IsOpenBonusExchange,
                    ServiceCharge = item.ServiceCharge,
                    StockAddressList = item.StockAddressList,
                    OverTimeMoney = item.OverTimeMoney,
                    OverTimeMoneyLimit = item.OverTimeMoneyLimit,
                };

                if (cardLevelCost != null)
                {
                    _model.Amount = cardLevelCost.Amount;
                    if (_model.ServiceCharge != null)
                    {
                        _model.ServiceCharge.Money = (decimal)cardLevelCost.Money;
                    }
                }

                if (item.IsOpenMemberCardConfig)
                {
                    _model.MemberCardConfigList = item.MemberCardConfigList;

                    var exists = item.MemberCardConfigList.Exists(d => d.ID == cardResult.Data.CardTypeID.Value);
                    if (exists)
                        _model.IsForVIP = true;
                }

                LeaseItemsList.Add(_model);

                //当天归还的需额外判断
                if (0 == item.LeaseDateLimit)
                {
                    // 需求1: 固定时段当天，计算可租借时段提醒文案
                    // 例如：当天22:00到期，提前0.5小时关闭，显示"可租借时段：每日21:30前"
                    if (item.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
                    {
                        var closeTime = item.LeaseTimeLimit.Subtract(TimeSpan.FromMinutes(item.LeaseTimeLimitNear));
                        _model.RemindTip = $"可租借时段：每日{closeTime:hh\\:mm}前";
                    }

                    if (now.TimeOfDay >= item.LeaseTimeLimit)
                    {
                        _model.DisableLease = true;
                        _model.Status = LeaseItemModelStatus.OutLeaseTimeLimit;
                        continue;
                    }
                    if (now.AddMinutes(item.LeaseTimeLimitNear).TimeOfDay >= item.LeaseTimeLimit)
                    {
                        _model.DisableLease = true;
                        _model.Status = LeaseItemModelStatus.NearLeaseTimeLimit;
                        continue;
                    }
                }
                if (0 >= item.Inventory)
                {
                    _model.Status = LeaseItemModelStatus.NoInventory;
                    // 需求2: 库存为0时显示"已租完"
                    _model.RemindTip = "已租完";
                    _model.DisableLease = true;
                    continue;
                }
                if (count >= item.LeaseLimit)
                {
                    _model.Status = LeaseItemModelStatus.ReachLeaseLimit;
                    // 需求3: 达到租借上限时显示"该物品租借次数已达上限（X/X）"
                    _model.RemindTip = $"该物品租借次数已达上限（{count}/{item.LeaseLimit}）";
                    _model.DisableLease = true;
                    continue;
                }
            }
            return new LeaseItemsResponse
            {
                Data = LeaseItemsList
            };
        }


        /// <summary>
        /// 查询租借物品信息 ,2022.4.15 增加可查询全量物品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<LeaseTotalItemsResponse> GetLeaseItemList(LeaseItemsRequest request)
        {

            var filter = LeaseItemInfoRepo.Filter.Where(e => e.MallID == request.MallID && e.IsShow && e.Status == LeaseItemStatus.OnShelves);


            var items = await leaseItemInfoRepo.GetListAsync(filter, sort: LeaseItemInfoRepo.Sort.Descending(e => e.Rank).Descending(o => o.ID), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            var totalCount = await leaseItemInfoRepo.CountAsync(filter);

            var LeaseItemsList = new List<LeaseItemModel>();
            var now = DateTime.Now;
            foreach (var item in items)
            {
                var _model = new LeaseItemModel()
                {
                    ID = item.ID,
                    Amount = item.Amount,
                    Name = item.Name,
                    NearTime = ((decimal)item.LeaseTimeLimitNear / 60) + "",
                    Image = item.Image,
                    Inventory = item.Inventory,
                    LeaseDateLimit = (int)item.LeaseDateLimit,
                    LeaseTimeLimit = item.LeaseTimeLimit,
                    LeaseLimit = item.LeaseLimit,
                    DateLimitType = item.DateLimitType,
                    LeaseTimeLimitEF = item.LeaseTimeLimit.TotalHours,
                    IsOpenMemberCardConfig = item.IsOpenMemberCardConfig,
                    IsOpenBonusExchange = item.IsOpenBonusExchange,
                    ServiceCharge = item.ServiceCharge,
                    StockAddressList = item.StockAddressList,
                    OverTimeMoney = item.OverTimeMoney,
                    OverTimeMoneyLimit = item.OverTimeMoneyLimit,

                };

                LeaseItemsList.Add(_model);
                //当天归还的需额外判断
                if (0 == item.LeaseDateLimit)
                {
                    if (now.TimeOfDay >= item.LeaseTimeLimit)
                    {
                        _model.Status = LeaseItemModelStatus.OutLeaseTimeLimit;
                        continue;
                    }
                    if (now.AddMinutes(item.LeaseTimeLimitNear).TimeOfDay >= item.LeaseTimeLimit)
                    {
                        _model.Status = LeaseItemModelStatus.NearLeaseTimeLimit;
                        continue;
                    }
                }
                if (0 >= item.Inventory)
                {
                    _model.Status = LeaseItemModelStatus.NoInventory;
                    continue;
                }
            }
            return new LeaseTotalItemsResponse
            {
                Data = new LeaseTotalItemModel()
                {
                    TotalCount = totalCount,
                    LeaseItems = LeaseItemsList
                }
            };
        }

        /// <summary>
        /// 获取物品详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<LeaseItemResponse> GetLeaseItemInfo(LeaseItemRequest request, long uid, bool isLimit)
        {
            var leaseItemsConfigModel = new LeaseConfigModel();
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                leaseItemsConfigModel.LeaseCountLimit = 0;
                leaseItemsConfigModel.IsOnlyReservation = true;
            }
            else
            {
                leaseItemsConfigModel = Mc.Util.ModelConverter.ConvertObject<LeaseConfig, LeaseConfigModel>(config);
            }

            if (leaseItemsConfigModel.LeaseCountLimit > 0 && isLimit)
            {
                //已租借数量
                var count = await bookStatisticsRepo.GetAllBookCount(request.MallID, uid);
                if (count >= leaseItemsConfigModel.LeaseCountLimit)
                {
                    return new LeaseItemResponse { Code = CodeEnum.Fail.GetValue(), Message = $"您已达到物品租借数量上限（{count}/{leaseItemsConfigModel.LeaseCountLimit}）" };
                }
            }

            var item = await leaseItemInfoRepo.GetAsync(d => d.ID == request.ID);
            var itemModel = Mc.Util.ModelConverter.ConvertObject<LeaseItemInfo, LeaseItemModel>(item);
            var cardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                UserID = uid,
                MallID = request.MallID
            });
            if (cardResult.Code != 1)
                return new LeaseItemResponse { Code = CodeEnum.Fail.GetValue(), Message = "查询会员等级失败" };
            itemModel.CardTypeID = cardResult.Data.CardTypeID.Value;
            if (string.IsNullOrEmpty(item.UpgradeUrl))
            {
                itemModel.UpgradeUrl = "";
            }
            List<CardLevelCost> costList = new List<CardLevelCost>();
            if (item.CardLevelAmountList.Count > 0 && item.ServiceCharge != null && item.ServiceCharge.CardLevelMoneyList.Count > 0)
            {
                foreach (var amount in item.CardLevelAmountList)
                {
                    var money = item.ServiceCharge.CardLevelMoneyList.Where(x => x.CardID == amount.CardID).FirstOrDefault();
                    if (money != null)
                    {
                        var costModel = new CardLevelCost()
                        {
                            CardID = amount.CardID,
                            Title = amount.Title,
                            Amount = amount.Money,
                            Money = money.Money
                        };
                        if (amount.CardID == itemModel.CardTypeID)
                        {
                            costList.Insert(0, costModel);
                        }
                        else
                        {
                            costList.Add(costModel);

                        }
                    }
                }
            }
            itemModel.CardLevelCostList = costList;
            itemModel.IsOpenMemberCardConfig = item.IsOpenMemberCardConfig;
            if (item.IsOpenMemberCardConfig)
            {
                itemModel.MemberCardConfigList = item.MemberCardConfigList;

                var exists = item.MemberCardConfigList.Exists(d => d.ID == cardResult.Data.CardTypeID.Value);
                if (exists)
                    itemModel.IsForVIP = true;

                List<CardLevelCost> vipCostList = new List<CardLevelCost>();
                foreach (var configInfo in item.MemberCardConfigList)
                {
                    var cost = costList.Where(x => x.CardID == configInfo.ID).FirstOrDefault();
                    if (cost != null)
                    {
                        if (cost.CardID == itemModel.CardTypeID)
                        {
                            vipCostList.Insert(0, cost);
                        }
                        else
                        {
                            vipCostList.Add(cost);

                        }
                    }
                }
                itemModel.CardLevelCostList = vipCostList;
            }

            if (itemModel.CardLevelCostList.Count <= 0)
            {
                List<CardLevelCost> oldCostList = new List<CardLevelCost>();
                oldCostList.Add(new CardLevelCost()
                {
                    Title = "费用",
                    CardID = 0,
                    Amount = item.Amount,
                    Money = item.ServiceCharge != null ? (double)item.ServiceCharge.Money : 0
                });
                itemModel.CardLevelCostList = oldCostList;
            }

            if (item.IsOpenBonusExchange)
                itemModel.BonusExchange = config.BonusExchange;
            if (itemModel.StockAddressList != null)
                itemModel.StockAddressList.RemoveAll(d => d.Count == 0);
            itemModel.LeaseTimeLimitEF = item.LeaseTimeLimit.TotalHours;
            itemModel.IsLossReturned = item.IsLossReturned;
            itemModel.IsSameAddress = config.IsSameAddress;
            return new LeaseItemResponse { Data = itemModel };
        }


        public static async Task<LeaseItemsConfigResponse> GetLeaseItemsConfig(LeaseItemsConfigRequest request, long uid)
        {
            var LeaseItemsConfigModel = new LeaseItemsConfigModel();
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                LeaseItemsConfigModel.LeaseCountLimit = 0;
                LeaseItemsConfigModel.IsOnlyReservation = true;
            }
            else
            {
                LeaseItemsConfigModel.LeaseCountLimit = config.LeaseCountLimit;
                LeaseItemsConfigModel.IsOnlyReservation = config.IsOnlyReservation;
            }
            LeaseItemsConfigModel.BookStatisticsCount = await bookStatisticsRepo.GetAllBookCount(request.MallID, uid);
            return new LeaseItemsConfigResponse
            {
                Data = LeaseItemsConfigModel
            };
        }
        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<LeaseOrdersResponse> GetLeaseOrders(LeaseOrdersRequest request, long uid)
        {
            var filter = LeaseOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.UID == uid);// && e.Status != LeaseOrderStatus.Loss);
            if (request.Status.HasValue)
            {
                switch (request.Status)
                {
                    case LeaseOrderStatus.WaitLend:
                        filter = LeaseOrderRepo.Filter.And(filter, LeaseOrderRepo.Filter.Where(e => e.Status == LeaseOrderStatus.WaitLend || e.Status == LeaseOrderStatus.Reservation));
                        break;
                    case LeaseOrderStatus.WaitRemand:
                        filter = LeaseOrderRepo.Filter.And(filter, LeaseOrderRepo.Filter.Where(e => e.Status == LeaseOrderStatus.WaitRemand || e.Status == LeaseOrderStatus.TimeOutWaitRemand || e.Status == LeaseOrderStatus.WaitUFPay));
                        break;
                    default:
                        filter = LeaseOrderRepo.Filter.And(filter, LeaseOrderRepo.Filter.Where(e => e.Status == request.Status.Value));
                        break;
                }
            }

            var config = await leaseConfigRepo.GetAsync(o => o.MallID == request.MallID);
            //查询匹配的订单
            var orders = await leaseOrderRepo.GetListAsync(filter, sort: LeaseOrderRepo.Sort.Descending(e => e.UpdateTime), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);
            if (orders == null)
            {
                return new LeaseOrdersResponse() { Data = new List<LeaseOrdersModel>() };
            }
            //查询订单集合包含的所有商品
            var items = await leaseItemInfoRepo.GetListAsync(LeaseItemInfoRepo.Filter.In(o => o.ID, orders.Select(o => o.LID)));
            if (items == null)
            {
                return new LeaseOrdersResponse() { Data = new List<LeaseOrdersModel>() };
            }
            ////查询用户当前可用积分
            //var userBonus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusAsync(new BonusGetRequest
            //{
            //    MallID = request.MallID,
            //    UserID = uid
            //});

            var itemDic = items.ToDictionary(o => o.ID, p => p);
            var leaseOrders = new List<LeaseOrdersModel>();

            //处理订单的各节点时间
            foreach (var orderInfo in orders)
            {
                var globalConfig = await leaseConfigRepo.GetAsync(d => d.MallID == request.MallID);

                var _order = Mc.Util.ModelConverter.ConvertObject<LeaseOrder, LeaseOrdersModel>(orderInfo);
                var leaseItemInfo = itemDic[_order.LID];

                _order.OverdueInfo = config.OverdueInfo;
                _order.LImage = leaseItemInfo.Image;

                switch (orderInfo.Status)
                {
                    case LeaseOrderStatus.Reservation:
                        _order.LeaseTime = _order.CreateTime.AddHours(config.DeliveryDeadline);
                        break;
                    case LeaseOrderStatus.WaitLend:
                        if (_order.PayTime.HasValue)
                        {
                            _order.LeaseTime = _order.CreateTime.AddHours(config.DeliveryDeadline);
                        }
                        _order.LeaseTime = _order.PayTime.Value.AddHours(config.DeliveryDeadline);
                        break;
                    case LeaseOrderStatus.Success:
                        if (orderInfo.RemandTime.HasValue && orderInfo.LeaseTime.HasValue)
                        {
                            _order.UseTime = Convert.ToDecimal(Math.Round((orderInfo.RemandTime.Value - orderInfo.LeaseTime.Value).TotalHours, 2));
                            if (orderInfo.ServiceCharge != null)
                            {
                                if (orderInfo.ServiceCharge.ServiceType == ServiceChargeEnum.Time)
                                {
                                    var usetime = Convert.ToDecimal((orderInfo.RemandTime.Value - orderInfo.LeaseTime.Value).TotalMinutes / 30.0);
                                    _order.UseMoney = Math.Round(usetime * orderInfo.ServiceCharge.Money, 2);
                                }
                                else
                                {
                                    _order.UseMoney = Math.Round(orderInfo.ServiceCharge.Money, 2);
                                }
                            }

                            //TODO::判断超时
                            if (orderInfo.RemandLimitTime.HasValue && orderInfo.RemandTime.Value > orderInfo.RemandLimitTime.Value)
                            {
                                var b = Convert.ToDecimal((orderInfo.RemandTime.Value - orderInfo.RemandLimitTime.Value).TotalMinutes / 30.0);
                                if (b <= 1M)
                                    _order.OverTime = decimal.Floor(b);
                                else
                                    _order.OverTime = decimal.Ceiling(b);
                                _order.OverMoney = Math.Round(_order.OverTime * leaseItemInfo.OverTimeMoney, 2);
                                if (_order.OverTimeMoneyLimit.HasValue && _order.OverMoney > _order.OverTimeMoneyLimit.Value)
                                {
                                    _order.OverMoney = _order.OverTimeMoneyLimit.Value;
                                }
                                _order.OverTime = Convert.ToDecimal(Math.Round((orderInfo.RemandTime.Value - orderInfo.RemandLimitTime.Value).TotalHours, 2));
                            }
                        }
                        break;
                    case LeaseOrderStatus.WaitRemand:
                    case LeaseOrderStatus.TimeOutWaitRemand:
                    case LeaseOrderStatus.WaitUFPay:
                        if (itemDic[_order.LID].DateLimitType == LeaseDateLimitType.FixedTimeInterval)
                        {
                            _order.RemandTime = _order.LeaseTime.Value.Date + itemDic[_order.LID].LeaseTimeLimit;
                            _order.RemandLimitTime = _order.LeaseTime.Value.Date + itemDic[_order.LID].LeaseTimeLimit;
                        }
                        else if (itemDic[_order.LID].DateLimitType == LeaseDateLimitType.EffectiveTime)
                        {
                            _order.RemandTime = _order.LeaseTime.Value + itemDic[_order.LID].LeaseTimeLimit;
                            _order.RemandLimitTime = _order.LeaseTime.Value + itemDic[_order.LID].LeaseTimeLimit; ;
                        }
                        //新增字段20230620
                        //if (userBonus.Code == 1)
                        //{
                        //    _order.TotalBonus = userBonus.Data.TotleBonus;
                        //}
                        var useEndTime = DateTime.Now;
                        _order.UseTime = Convert.ToDecimal(Math.Round((useEndTime - orderInfo.LeaseTime.Value).TotalHours, 2));
                        if (orderInfo.ServiceCharge != null)
                        {
                            if (orderInfo.ServiceCharge.ServiceType == ServiceChargeEnum.Time)
                            {
                                var usetime = Convert.ToDecimal((useEndTime - orderInfo.LeaseTime.Value).TotalMinutes / 30.0);
                                _order.UseMoney = Math.Round(usetime * orderInfo.ServiceCharge.Money, 2);
                            }
                            else
                            {
                                _order.UseMoney = Math.Round(orderInfo.ServiceCharge.Money, 2);
                            }
                        }

                        //TODO::判断超时
                        if (orderInfo.RemandLimitTime.HasValue && DateTime.Now > orderInfo.RemandLimitTime.Value)
                        {
                            var b = Convert.ToDecimal((useEndTime - orderInfo.RemandLimitTime.Value).TotalMinutes / 30.0);
                            if (b <= 1M)
                                _order.OverTime = decimal.Floor(b);
                            else
                                _order.OverTime = decimal.Ceiling(b);
                            _order.OverMoney = Math.Round(_order.OverTime * leaseItemInfo.OverTimeMoney, 2);
                            if (_order.OverTimeMoneyLimit.HasValue && _order.OverMoney > _order.OverTimeMoneyLimit.Value)
                            {
                                _order.OverMoney = _order.OverTimeMoneyLimit.Value;
                            }
                            //_order.OverTime = _order.OverTime / 2;
                            _order.OverTime = Convert.ToDecimal(Math.Round((useEndTime - orderInfo.RemandLimitTime.Value).TotalHours, 2));

                        }
                        var totalMoney = _order.UseMoney + _order.OverMoney;
                        _order.TotalUseMoney = totalMoney;
                        //if (config.BonusExchange > 0 && leaseItemInfo.IsOpenBonusExchange)
                        //{
                        //    if (totalMoney * config.BonusExchange > Convert.ToDecimal(_order.TotalBonus))
                        //    {
                        //        _order.TotalUseBonus = Convert.ToInt32(_order.TotalBonus) / config.BonusExchange * config.BonusExchange;
                        //        _order.TotalUseMoney = totalMoney - Convert.ToInt32(_order.TotalUseBonus / config.BonusExchange);//总费用-抵扣费用=剩余缴纳费用
                        //    }
                        //    else
                        //    {
                        //        _order.TotalUseBonus = Convert.ToInt32(Math.Floor(totalMoney * config.BonusExchange));
                        //        _order.TotalUseMoney = 0;
                        //    }
                        //}
                        _order.TotalMoney = totalMoney;
                        break;
                }
                if (_order.Status == LeaseOrderStatus.RefundFailed)
                {
                    _order.Status = LeaseOrderStatus.Refunding;
                }
                leaseOrders.Add(_order);
            }
            return new LeaseOrdersResponse
            {
                Data = leaseOrders
            };
        }

        public static async Task<ContractModel.ResponseModel<LeaseResultModel>> GetZJULeaseResult(LeaseResultRequest request, long uid)
        {
            var res = new ContractModel.ResponseModel<LeaseResultModel>();
            #region  查config
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                res.Code = 0;
                res.Message = "物品租借配置不存在";
                return res;
            }
            #endregion
            #region 查订单
            var order = await leaseOrderRepo.GetAsync(e => e.UFOrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == uid);//查订单
            if (order == null)
            {
                res.Code = 0;
                res.Message = "订单不存在";
                return res;
            }
            var address = config.Address;
            if (order.ReceivekAddress != null && !string.IsNullOrEmpty(order.ReceivekAddress.Address))
            {
                address = order.ReceivekAddress.Address;
            }
            var LeaseResultModel = new LeaseResultModel()
            {
                OrderID = order.ID,
                PayOrderID = order.UFPayOrderID,
                TakeTime = order.CreateTime.AddHours(config.DeliveryDeadline),
                OrderNo = order.UFOrderNo,
                Status = order.UFStatus,
                Address = address,
                SuccessfullyBooked = config.SuccessfullyBooked
            };
            if (string.IsNullOrEmpty(config.SuccessfullyBooked))
            {
                LeaseResultModel.SuccessfullyBooked = "凭二维码至商场客服台领取租借物品";
            }
            #endregion
            #region 查电话
            // 查询服务电话
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code == 1)
            {
                LeaseResultModel.ServiceTel = mallRes.Data.Telphone;
            }
            res.Data = LeaseResultModel;
            #endregion
            return res;
        }
        public static async Task<ContractModel.ResponseModel<LeaseResultModel>> GetLeaseResult(LeaseResultRequest request, long uid)
        {
            var res = new ContractModel.ResponseModel<LeaseResultModel>();
            #region  查config
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (config == null)
            {
                res.Code = 0;
                res.Message = "物品租借配置不存在";
                return res;
            }
            #endregion
            #region 查订单
            var order = await leaseOrderRepo.GetAsync(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == uid);//查订单
            if (order == null)
            {
                res.Code = 0;
                res.Message = "订单不存在";
                return res;
            }
            var address = config.Address;
            if (order.ReceivekAddress != null && !string.IsNullOrEmpty(order.ReceivekAddress.Address))
            {
                address = order.ReceivekAddress.Address;
            }
            var LeaseResultModel = new LeaseResultModel()
            {
                OrderID = order.ID,
                PayOrderID = order.PayOrderID,
                TakeTime = order.CreateTime.AddHours(config.DeliveryDeadline),
                OrderNo = order.OrderNo,
                Status = order.Status,
                Address = address,
                SuccessfullyBooked = config.SuccessfullyBooked
            };
            if (string.IsNullOrEmpty(config.SuccessfullyBooked))
            {
                LeaseResultModel.SuccessfullyBooked = "凭二维码至商场客服台领取租借物品";
            }
            #endregion
            #region 查电话
            // 查询服务电话
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code == 1)
            {
                LeaseResultModel.ServiceTel = mallRes.Data.Telphone;
            }
            res.Data = LeaseResultModel;
            #endregion
            return res;
        }

        #region 取消订单、取消支付单
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<LeaseOrdersModel>> cancelOrder(cancelOrderRequest request, long uid)
        {
            var filter = LeaseOrderRepo.Filter.Where(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == uid);
            //查订单
            var order = await leaseOrderRepo.GetAsync(filter);
            //查会员信息
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.MallID, UID = uid });
            //查配置
            var config = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
            if (order == null)
            {
                return new ContractModel.ResponseModel<LeaseOrdersModel>()
                {
                    Code = CodeEnum.Fail.GetValue(),
                    Message = "订单不存在"
                };
            }
            if (userRes.Code != 1)
            {
                return new ContractModel.ResponseModel<LeaseOrdersModel>()
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            if (order.Status == LeaseOrderStatus.Reservation || order.Status == LeaseOrderStatus.WaitPay)//已预约或者待支付
            {
                order.Status = LeaseOrderStatus.Close;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new LeaseOrderRecordLog()
                {
                    Operation = "业务系统 ---> 用户取消订单成功",
                    UpdateTime = DateTime.Now,
                    Updator = userRes.Data.UserName,
                    UpdatorID = uid
                });
                var leaseItem = await leaseConfigRepo.GetAsync(e => e.MallID == request.MallID);
                await leaseOrderRepo.UpdateOneAsync(filter, order);
                await RevertStock(config, order, order.ReceivekAddress.AddressId);
                return new ContractModel.ResponseModel<LeaseOrdersModel>();
            }
            else if (order.Status == LeaseOrderStatus.WaitLend)
            {//已支付
                return await Refund(order, userRes.Data, config);
            }
            else
            {
                return new ContractModel.ResponseModel<LeaseOrdersModel>()
                {
                    Code = CodeEnum.Fail.GetValue(),
                    Message = "该订单不能取消"
                };
            }

        }
        /// <summary>
        /// 取消使用费订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<LeaseOrdersModel>> CancelUFOrder(cancelOrderRequest request, long uid)
        {
            var filter = LeaseOrderRepo.Filter.Where(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == uid);
            //查订单
            var order = await leaseOrderRepo.GetAsync(filter);
            //查会员信息
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.MallID, UID = uid });

            if (order == null)
            {
                return new ContractModel.ResponseModel<LeaseOrdersModel>()
                {
                    Code = CodeEnum.Fail.GetValue(),
                    Message = "订单不存在"
                };
            }
            if (userRes.Code != 1)
            {
                return new ContractModel.ResponseModel<LeaseOrdersModel>()
                {
                    Code = userRes.Code,
                    Message = userRes.Message
                };
            }
            if (order.UFStatus == LeaseOrderStatus.WaitPay)//待支付
            {
                order.UFStatus = LeaseOrderStatus.Close;
                order.UpdateTime = DateTime.Now;
                order.Log("业务系统", "用户取消使用费支付单", uid, userRes.Data.UserName);

                if (order.IsOpenBonusExchange && order.UFUseBonus.HasValue && order.UFUseBonus.Value > 0)
                {
                    var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest
                    {
                        UserID = order.UID,
                        MallID = order.MallID,
                        RefID = order.UFOrderNo,// ufOrderNo,
                        BonusAction = ClientUser.Enum.BonusAction.GoodsLease_Redu,
                        Bonus = order.UFUseBonus.Value,
                        RollBackRefID = order.UFOrderNo + "_Revoke"
                    });
                    if (bonusResult.Code == 1)
                    {
                        order.UFUseBonus = 0;//还原已使用积分
                        order.Log("业务系统", "使用费支付超时，已抵扣积分回滚成功", service_updatorID, service_updator);
                        await leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                    }
                    else
                    {
                        return new ContractModel.ResponseModel<LeaseOrdersModel>()
                        {
                            Code = CodeEnum.Fail.GetValue(),
                            Message = "取消支付，积分回滚失败"
                        };
                    }
                }
                else
                {
                    //未抵扣积分，直接变更状态
                    await leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                }

                return new ContractModel.ResponseModel<LeaseOrdersModel>();
            }
            else
            {
                return new ContractModel.ResponseModel<LeaseOrdersModel>()
                {
                    Code = CodeEnum.Fail.GetValue(),
                    Message = "该订单不能取消"
                };
            }

        }
        #endregion

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="userInfo"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<LeaseOrdersModel>> Refund(LeaseOrder order, UserCModel userInfo, LeaseConfig config)
        {
            var res = new ContractModel.ResponseModel<LeaseOrdersModel>();
            //查订单
            var filter = LeaseOrderRepo.Filter.Where(e => e.OrderNo == order.OrderNo && e.MallID == order.MallID && e.UID == userInfo.ID);
            var refundOrderID = "ZJ_refund_" + order.OrderNo;
            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
            {
                Amount = (decimal)order.Amount,
                OperatorName = userInfo.UserName,
                OperatorUserId = userInfo.ID,
                OrderNo = order.PayOrderID,
                RefundDes = "取消订单",
                RefundNo = refundOrderID
            });
            if (refundRes.Code == 1)
            {
                order.Status = LeaseOrderStatus.Refunding;
                order.UpdateTime = DateTime.Now;
                order.refundOrderID = refundOrderID;
                order.Logs.Add(new LeaseOrderRecordLog()
                {
                    Operation = "业务系统 ---> 用户创建退款单成功",
                    UpdateTime = DateTime.Now,
                    Updator = userInfo.UserName,
                    UpdatorID = userInfo.ID
                });
                await leaseOrderRepo.UpdateOneAsync(filter, order);
                //更新库存
                await RevertStock(config, order, order.ReceivekAddress.AddressId);

                res.Code = CodeEnum.Success.GetValue();
                res.Message = "退款单创建成功";
                return res;
            }
            else
            {
                order.Logs.Add(new LeaseOrderRecordLog()
                {
                    Operation = $"业务系统--->用户创建退款单失败,{refundRes.Message}",
                    UpdateTime = DateTime.Now,
                    Updator = userInfo.UserName,
                    UpdatorID = userInfo.ID
                });
                await leaseOrderRepo.UpdateOneAsync(filter, order);
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "退款单创建失败-" + refundRes.Message;
                return res;
            }

        }

        #region 支付中心回调

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayBookOrderNotify(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            var order = await leaseOrderRepo.GetAsync(e => e.OrderNo == notify.OrderNo && e.PayOrderID == notify.PayOrderId);
            string desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1}的待支付的订单未找到", notify.OrderNo, notify.PayOrderId);
                result.Code = 0;
                result.Message = desc;
                return result;
            }

            if ((decimal)order.Amount != notify.Amount)
            {
                desc = string.Format("支付中心 ---> 支付完成,但订单支付金额{0}不等于订单金额{1}", notify.Amount, order.Amount);
                order.Logs.Add(new LeaseOrderRecordLog
                {
                    Operation = desc,
                    UpdateTime = DateTime.Now,
                    Updator = "支付回调"
                });
                await leaseOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                result.Code = 0;
                result.Message = desc;
                return result;
            }
            //支付时间
            order.PayTime = notify.PaymentTime;

            order.Logs.Add(new LeaseOrderRecordLog
            {
                Operation = "支付中心 ---> 支付完成,订单状态变更内容变更为:已支付待出借",
                UpdateTime = DateTime.Now,
                Updator = "支付回调"
            });
            //var DeliveryDeadline = 2;
            //var config = await leaseConfigRepo.GetAsync(e => e.MallID == order.MallID);
            //if (config != null)
            //{
            //    DeliveryDeadline = config.DeliveryDeadline;
            //}
            await leaseOrderRepo.FindOneAndUpdateAsync(LeaseOrderRepo.Filter.Where(e => e.ID == order.ID), LeaseOrderRepo.Update
                .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                .Set(e => e.Status, LeaseOrderStatus.WaitLend)
                .Set(e => e.Logs, order.Logs)
                .Set(e => e.PayTime, notify.PaymentTime)
                .Set(e => e.PayType, (Mc.Mall.Enum.PayType)notify.PayChannel)
                .Set(e => e.UpdateTime, DateTime.Now));
            //.Set(e => e.RemandLimitTime, order.PayTime.Value.Date + order.LeaseTimeLimit))
            result.Code = 1;

            var config = await leaseConfigRepo.GetAsync(e => e.MallID == order.MallID);
            if (config.IsOnlyReservation == false)
            {
                //押金 支付成功，待出借，发消息
                SendMessage(config, order, LeaseRemindType.WaitLend);
            }

            return result;

        }

        /// <summary>
        /// 使用费-----支付回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayUseFeeNotify(AppPayNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            var order = await leaseOrderRepo.GetAsync(e => e.UFOrderNo == notify.OrderNo && e.UFPayOrderID == notify.PayOrderId);
            string desc = string.Empty;

            if (order == null)
            {
                desc = string.Format("支付中心 ---> 订单号:{0},使用费支付单号:{1}的待支付的订单未找到", notify.OrderNo, notify.PayOrderId);
                result.Code = 0;
                result.Message = desc;
                return result;
            }

            if ((decimal)order.UFAmount != notify.Amount)
            {
                desc = string.Format("支付中心 ---> 支付完成,但订单支付金额{0}不等于订单金额{1}", notify.Amount, order.UFAmount);
                order.Logs.Add(new LeaseOrderRecordLog
                {
                    Operation = desc,
                    UpdateTime = DateTime.Now,
                    Updator = "支付回调"
                });
                await leaseOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                result.Code = 0;
                result.Message = desc;
                return result;
            }
            if (order.UFStatus == LeaseOrderStatus.Success)
            {
                result.Code = 1;
                return result;
            }

            //支付时间
            order.UFPayTime = notify.PaymentTime;


            //todo 物品租借归还成功事件
            LeaseOrderSuccessNotification(order);


            order.Logs.Add(new LeaseOrderRecordLog
            {
                Operation = "支付中心 ---> 支付完成,订单状态变更内容变更为:已支付使用费",
                UpdateTime = DateTime.Now,
                Updator = "支付回调"
            });
            await leaseOrderRepo.FindOneAndUpdateAsync(LeaseOrderRepo.Filter.Where(e => e.ID == order.ID), LeaseOrderRepo.Update
                .Set(e => e.UFPaymentPlatformTradeNo, notify.TransactionId)
                .Set(e => e.UFStatus, LeaseOrderStatus.Success)
                .Set(e => e.Logs, order.Logs)
                .Set(e => e.UFPayTime, notify.PaymentTime)
                .Set(e => e.UFPayType, (Mc.Mall.Enum.PayType)notify.PayChannel)
                .Set(e => e.UpdateTime, DateTime.Now));
            //await leaseItemInfoRepo.IncInventory(order.LID, 1, order.RemandAddress);
            //查配置
            var config = await leaseConfigRepo.GetAsync(d => d.MallID == order.MallID);
            await RevertStock(config, order, order.RemandAddress.AddressId);

            //退押金
            await RemandItem(order);

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 退款 回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public static async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackNotify(AppRefundNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(notify.RefundNo))
            {
                result.Code = 0;// CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }
            var order = await leaseOrderRepo.GetAsync(LeaseOrderRepo.Filter.Where(e => e.refundOrderID == notify.RefundNo));
            var desc = string.Empty;
            if (order == null)
            {
                desc = string.Format("退款单号为:{0}的退款订单未找到", notify.RefundNo);
                result.Code = 0;//CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            if (notify.Success)
            {
                if (order.Status != LeaseOrderStatus.Refunding && order.Status != LeaseOrderStatus.RefundFailed)
                {
                    result.Code = 0;//CodeEnum.Fail.GetValue();
                    result.Message = "订单状态不是退款中";
                    return result;
                }

                //判断订单是完成还是关闭
                if (order.RemandTime.HasValue)
                {
                    //已完成订单退款
                    order.Status = LeaseOrderStatus.Success;
                }
                else
                {
                    //未完成订单退款
                    order.Status = LeaseOrderStatus.Close;
                }
                order.RefundTime = DateTime.Now;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new LeaseOrderRecordLog()
                {
                    Operation = "支付中心 ---> 退款完成,收到支付中心退款结果通知，退款结果：成功",
                    UpdateTime = DateTime.Now,
                    Updator = "退款回调",
                });
                var config = await leaseConfigRepo.GetAsync(e => e.MallID == order.MallID);
                await leaseOrderRepo.UpdateOneAsync(LeaseOrderRepo.Filter.Where(e => e.refundOrderID == notify.RefundNo), order);
                //在确认归还时恢复库存
                //await RevertStock(config, order);
            }
            else
            {
                var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                order.Status = LeaseOrderStatus.RefundFailed;
                order.UpdateTime = DateTime.Now;
                order.Logs.Add(new LeaseOrderRecordLog()
                {
                    Operation = $"支付中心 ---> {desc}",
                    UpdateTime = DateTime.Now,
                    Updator = "退款回调",
                });
                await leaseOrderRepo.UpdateOneAsync(LeaseOrderRepo.Filter.Where(e => e.refundOrderID == notify.RefundNo), order);
            }
            result.Code = 1;// CodeEnum.Success.GetValue();
            return result;
        }

        #endregion

        #region 查询订单 已归还 待支付

        /// <summary>
        /// 获取订单状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<LeaseStatusModel>> GetLeaseOrderStatus(LeaseResultRequest request, long uid)
        {
            var filter = LeaseOrderRepo.Filter.Where(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID && e.UID == uid);
            //查订单
            var order = await leaseOrderRepo.GetAsync(filter);

            if (order == null)
            {
                return new ContractModel.ResponseModel<LeaseStatusModel>()
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = "订单不存在"
                };
            }

            //if (order.Status != LeaseOrderStatus.WaitUFPay)//已归还，使用费待支付
            //{
            //    return new ContractModel.ResponseModel<LeaseStatusModel>()
            //    {
            //        Code = CodeEnum.Fail.GetValue(),
            //        Message = "订单状态不是待支付"
            //    };
            //}
            var orderRes = new LeaseStatusModel();
            orderRes.Status = order.Status;
            if (order.RemandAddress != null)
            {
                orderRes.AddressId = order.RemandAddress.AddressId;//归还点 地址
                orderRes.Address = order.RemandAddress.AddressId;//归还点 地址
            }
            orderRes.OrderNo = order.OrderNo;

            return new ContractModel.ResponseModel<LeaseStatusModel>()
            {
                Data = orderRes
            };

        }
        #endregion

        #region 订单周期任务
        /// <summary>
        /// 订单管理任务
        /// </summary>
        /// <returns></returns>
        public static async Task OrderManagerJob()
        {
            var configs = await leaseConfigRepo.GetListAsync(o => o.MallID > 0);
            //异步处理
            var _ = Task.Run(async () =>
            {
                #region
                foreach (var config in configs)
                {
                    //处理未支付订单
                    await NotPayOrder(config);
                    //处理使用费 未支付订单
                    await UFNotPayOrder(config);
                    //处理未出借订单
                    await NotLeaseOrder(config);
                    //处理归还逾期订单
                    await NotRemandOrder(config);
                }
                #endregion

            });

        }

        /// <summary>
        /// 未支付订单
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private static async Task NotPayOrder(LeaseConfig config)
        {
            var tagTime = DateTime.Now.AddMinutes(-20);
            var orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.WaitPay);
            foreach (var order in orders)
            {
                //关闭逾期未支付订单
                if (order.CreateTime < tagTime)
                {
                    order.Status = LeaseOrderStatus.Close;
                    order.Log("业务系统", "支付超时，订单状态变更为:已关闭", service_updatorID, service_updator);
                    await leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                    if (order.ReceivekAddress != null)
                    {
                        await RevertStock(config, order, order.ReceivekAddress.AddressId);
                    }
                }
            }
        }
        /// <summary>
        /// 使用费未支付订单
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private static async Task UFNotPayOrder(LeaseConfig config)
        {
            var tagTime = DateTime.Now.AddMinutes(-20);
            var retryTime = DateTime.Now.AddMinutes(-35);//重试失败15次，停止重试；
            var orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.UFStatus == LeaseOrderStatus.WaitPay);
            foreach (var order in orders)
            {
                //关闭逾期未支付使用费订单
                if (order.UFCreateTime.HasValue && order.UFCreateTime < tagTime)
                {
                    order.UFStatus = LeaseOrderStatus.Close;
                    order.Log("业务系统", "使用费支付超时，使用费订单状态变更为:已关闭", service_updatorID, service_updator);
                    if (order.IsOpenBonusExchange && order.UFUseBonus.HasValue && order.UFUseBonus.Value > 0)
                    {
                        var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest
                        {
                            UserID = order.UID,
                            MallID = order.MallID,
                            RefID = order.UFOrderNo,// ufOrderNo,
                            BonusAction = ClientUser.Enum.BonusAction.GoodsLease_Redu,
                            Bonus = order.UFUseBonus.Value,
                            RollBackRefID = order.UFOrderNo + "_Revoke"
                        });
                        if (bonusResult.Code == 1)
                        {
                            order.UFUseBonus = 0;//还原已使用积分
                            order.Log("业务系统", "使用费支付超时，已抵扣积分回滚成功", service_updatorID, service_updator);
                            await leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                        }
                        else
                        {
                            if (order.UFCreateTime < retryTime)
                            {
                                order.UFStatus = LeaseOrderStatus.Close;
                                order.Log("业务系统", "使用费支付超时，回滚积分多次失败，订单状态变更为：已关闭", service_updatorID, service_updator);
                                await leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                            }
                            else
                            {
                                order.UFStatus = LeaseOrderStatus.WaitPay;//状态不变，继续退积分
                                order.Log("业务系统", "使用费支付超时，已抵扣积分回滚失败", service_updatorID, service_updator);
                                await leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                            }
                        }
                    }
                    else
                    {
                        //未抵扣积分，直接变更状态
                        await leaseOrderRepo.ChangeUFStatusByOrderNoAsync(order);
                    }
                }
            }
        }
        /// <summary>
        /// 未出借订单
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private static async Task NotLeaseOrder(LeaseConfig config)
        {
            var tagTime = DateTime.Now.AddHours(-config.DeliveryDeadline);
            var orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && (o.Status == LeaseOrderStatus.WaitLend || o.Status == LeaseOrderStatus.Reservation));
            foreach (var order in orders)
            {
                ////判断是否超过出借时间
                //var tagTime2 = DateTime.Now.Date + order.LeaseTimeLimit;
                //if (tagTime2 < tagTime)
                //{
                //    tagTime = tagTime2;
                //}
                //关闭逾期未提货订单
                switch (order.Status)
                {

                    case LeaseOrderStatus.Reservation:
                        if (order.CreateTime < tagTime)
                        {
                            order.Status = LeaseOrderStatus.Close;
                            order.Log("业务系统", "提货超时，订单状态变更为:已关闭", service_updatorID, service_updator);
                            //更新库存
                            if (order.ReceivekAddress != null)
                            {
                                await RevertStock(config, order, order.ReceivekAddress.AddressId);
                            }
                            //await IncStockAddress(order.LID, order.ReceivekAddress.AddressId);
                            await leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                        }
                        break;
                    case LeaseOrderStatus.WaitLend:
                        if (order.PayTime < tagTime)
                        {
                            order.Status = LeaseOrderStatus.Refunding;
                            //存在支付信息
                            if (!string.IsNullOrEmpty(order.PayOrderID))
                            {
                                //退款
                                order.Status = LeaseOrderStatus.Refunding;
                                var refundOrderID = "ZJ_refund_" + order.OrderNo;
                                order.refundOrderID = refundOrderID;
                                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                                {
                                    Amount = (decimal)order.Amount,
                                    OperatorName = service_updator,
                                    OperatorUserId = service_updatorID,
                                    OrderNo = order.PayOrderID,
                                    RefundDes = "提货超时,退还押金",
                                    RefundNo = refundOrderID
                                });

                                order.Log("业务系统", "提货超时，订单状态变更为:退款中", service_updatorID, service_updator);
                                if (refundRes.Code == 1)
                                {
                                    await leaseOrderRepo.Refund(order);
                                }
                                else
                                {
                                    order.Status = LeaseOrderStatus.RefundFailed;
                                    order.Log("业务系统", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", service_updatorID, service_updator);
                                    await leaseOrderRepo.RefundFaild(order);
                                }
                                //更新库存
                                if (order.ReceivekAddress != null)
                                {
                                    await RevertStock(config, order, order.ReceivekAddress.AddressId);
                                }
                                //await IncStockAddress(order.LID, order.ReceivekAddress.AddressId);
                            }
                            else
                            {
                                order.Status = LeaseOrderStatus.Close;
                                order.Log("业务系统", "提货超时，订单状态变更为:已关闭", service_updatorID, service_updator);
                                //更新库存
                                if (order.ReceivekAddress != null)
                                {
                                    await RevertStock(config, order, order.ReceivekAddress.AddressId);
                                }
                                //await IncStockAddress(order.LID, order.ReceivekAddress.AddressId);
                                await leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                            }
                        }
                        break;
                }
            }
        }

        private static async Task IncStockAddress(long lid, string addressId)
        {
            var leaseItem = await leaseItemInfoRepo.GetAsync(d => d.ID == lid);
            var stock = leaseItem.StockAddressList.Where(d => d.AddressId == addressId).FirstOrDefault();
            stock.Count = stock.Count + 1;
            await leaseItemInfoRepo.UpdateOneAsync(d => d.ID == lid,
                LeaseItemInfoRepo.Update.Set(d => d.StockAddressList, leaseItem.StockAddressList));
        }
        /// <summary>
        /// 未归还订单
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private static async Task NotRemandOrder(LeaseConfig config)
        {
            DateTime now = DateTime.Now;
            var orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.WaitRemand && o.RemandLimitTime.HasValue && o.RemandLimitTime <= now);
            if (orders != null && orders.Count > 0)
            {
                foreach (var order in orders)
                {
                    order.Status = LeaseOrderStatus.TimeOutWaitRemand;
                    order.Log("业务系统", "归还超时，订单状态变更为:待归还(已超时)", service_updatorID, service_updator);
                    await leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
                }
            }
        }

        #endregion

        #region 库存提醒周期任务
        /// <summary>
        /// 库存提醒周期任务
        /// </summary>
        /// <returns></returns>
        public static async Task ReminderJob()
        {
            //异步处理
            var _ = Task.Run(async () =>
            {
                // 开启库存提醒的商场
                var configs = await leaseConfigRepo.GetListAsync(e => e.IsInventoryReminder == true);

                #region  逻辑处理
                if (configs != null && configs.Count > 0)
                {
                    foreach (var config in configs)
                    {
                        // 当前时间
                        var nowHour = DateTime.Now.Hour;
                        //在配置的时间段开始和结束各处理一次
                        if (config.ReminderBegin == nowHour || config.ReminderEnd == nowHour)
                        {
                            //查询低库存物品
                            var items = await leaseItemInfoRepo.GetListAsync(o => o.MallID == config.MallID && o.IsShow && o.Status == Enum.Lease.LeaseItemStatus.OnShelves && o.Inventory <= config.InventoryLowNum);
                            if (items.Count > 0)
                            {
                                var mobiles = config.ReminderMobiles.Split(',');
                                //消息中心V1已下线，此处仅保留消息中心V2发送
                                try
                                {
                                    var request2 = new MessageCenter2.Client.contract.SendMessageRequest
                                    {
                                        MallId = config.MallID,
                                        Module = "LeaseItem",
                                        Event = "LeaseLeaseInventoryReminder",
                                        // 参数
                                        Parameters = new Dictionary<string, string> {
                                               { "ItemName",string.Join("、",items.Select(o=>o.Name))},
                                         }
                                    };


                                    //new Task(async () => {
                                        foreach (var mobile in mobiles)
                                        {
                                            request2.UserAuth = new MessageCenter2.Client.contract.UserAuth()
                                            {
                                                Mobile = mobile
                                            };
                                            var response2 = await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(request2);
                                            Mc.Util.Loger.GetInstance.LogInfo("短信提醒：" + response2.Code + "--" + response2.Data);

                                        }
                         //}).Start();
                                }
                                catch (Exception)
                                {

                                }
                            }
                        }
                    }
                }
                #endregion
            });

        }

        #endregion

        #region 订单通知周期任务
        /// <summary>
        /// 订单通知周期任务
        /// </summary>
        /// <returns></returns>
        public static async Task OrderReminderJob()
        {
            var configs = await leaseConfigRepo.GetListAsync(o => o.MallID > 0);
            var configDic = configs.ToDictionary(o => o.MallID, o => o);

            //异步处理
            var _ = Task.Run(async () =>
            {
                #region 待出借通知
                DateTime now = DateTime.Now.ToDateTimeMinute();
                DateTime reminderStartTime;
                DateTime reminderEndTime;
                foreach (var config in configs)
                {
                    //30分提醒
                    reminderStartTime = now.AddMinutes(30).AddHours(-config.DeliveryDeadline);
                    reminderEndTime = reminderStartTime.AddMinutes(1);
                    //需通知订单 - 仅预约
                    var _orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.Reservation && o.CreateTime >= reminderStartTime && o.CreateTime < reminderEndTime);
                    //发送待出借通知
                    await SendMitleMessage(config, _orders, LeaseRemindType.WaitLend);
                    _orders.Clear();

                    //需通知订单 - 普通
                    _orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.WaitLend && o.PayTime >= reminderStartTime && o.PayTime < reminderEndTime);
                    //发送待出借通知
                    await SendMitleMessage(config, _orders, LeaseRemindType.WaitLend);
                    _orders.Clear();

                    //10分钟提醒
                    reminderStartTime = now.AddMinutes(10).AddHours(-config.DeliveryDeadline);
                    reminderEndTime = reminderStartTime.AddMinutes(1);
                    //需通知订单 - 仅预约
                    _orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.Reservation && o.CreateTime >= reminderStartTime && o.CreateTime < reminderEndTime);
                    //发送待出借通知
                    await SendMitleMessage(config, _orders, LeaseRemindType.WaitLend);
                    _orders.Clear();

                    //需通知订单 - 普通
                    _orders = await leaseOrderRepo.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.WaitLend && o.PayTime >= reminderStartTime && o.PayTime < reminderEndTime);
                    //发送待出借通知
                    await SendMitleMessage(config, _orders, LeaseRemindType.WaitLend);
                    _orders.Clear();
                }
                //orders.Where(o=>o.)
                #endregion

                #region 待归还通知 一天和一小时

                reminderStartTime = now.AddHours(1);
                reminderEndTime = now.AddHours(1).AddMinutes(1);
                var orders = await leaseOrderRepo.GetWaitRemandList(reminderStartTime, reminderEndTime);
                //发送待归还通知
                await SendMitleMessage(configDic, orders, LeaseRemindType.WaitRemand);
                orders.Clear();

                reminderStartTime = now.AddDays(1);
                reminderEndTime = now.AddDays(1).AddMinutes(1);
                orders = await leaseOrderRepo.GetWaitRemandList(reminderStartTime, reminderEndTime);
                //发送待归还通知
                await SendMitleMessage(configDic, orders, LeaseRemindType.WaitRemand);
                #endregion

            });
        }
        #endregion

        #region 发消息通知
        /// <summary>
        /// 发多条消息，控制并发数，会更改leaseConfigDic，不可在leaseConfigDic的foreach中调用
        /// </summary>
        /// <param name="leaseConfigDic">商场配置字典</param>
        /// <param name="orders">订单集合</param>
        /// <param name="type">消息类型</param>
        /// <param name="threads">并发数</param>
        /// <returns></returns>
        private static async Task SendMitleMessage(Dictionary<long, LeaseConfig> leaseConfigDic, IEnumerable<LeaseOrder> orders, LeaseRemindType type, int threads = 4)
        {
            int i = 0;
            List<Task> tasks = new List<Task>();
            orders = orders.Distinct(new LambdaComparer<LeaseOrder>((a, b) => a.OrderNo == b.OrderNo, null));
            foreach (var order in orders)
            {
                i++;
                if (!leaseConfigDic.ContainsKey(order.MallID))
                {
                    var leaseConfig = await leaseConfigRepo.GetAsync(o => o.MallID == order.MallID);
                    leaseConfigDic[order.MallID] = leaseConfig;
                }
                tasks.Add(Task.Run(() =>
                {
                    SendMessage(leaseConfigDic[order.MallID], order, type);
                }));

                if (tasks.Count == threads || i == orders.Count())
                {
                    await Task.WhenAll(tasks);
                    tasks.Clear();
                }
            }
        }

        /// <summary>
        /// 发多条消息，控制并发数
        /// </summary>
        /// <param name="leaseConfig">商场配置</param>
        /// <param name="orders">订单集合</param>
        /// <param name="type">消息类型</param>
        /// <param name="threads">并发数</param>
        private static async Task SendMitleMessage(LeaseConfig leaseConfig, IEnumerable<LeaseOrder> orders, LeaseRemindType type, int threads = 4)
        {
            int i = 0;
            List<Task> tasks = new List<Task>();
            orders = orders.Distinct(new LambdaComparer<LeaseOrder>((a, b) => a.OrderNo == b.OrderNo, null));
            foreach (var order in orders)
            {
                i++;
                tasks.Add(Task.Run(() =>
                {
                    SendMessage(leaseConfig, order, type);
                }));

                if (tasks.Count == threads || i == orders.Count())
                {
                    await Task.WhenAll(tasks);
                    tasks.Clear();
                }
            }
        }

        /// <summary>
        /// 物品租借订单完结 消息通知
        /// </summary>
        /// <param name="leaseOrder"></param>
        /// <returns></returns>
        private static void LeaseOrderSuccessNotification(LeaseOrder leaseOrder)
        {
            var message = new
            {
                MallID = leaseOrder.MallID,
                UserId = leaseOrder.UID,
                LeaseType = 1,
                OrderNo = leaseOrder.OrderNo,//订单编号
                Status = 1, //完成
                ItemTitle = leaseOrder.LName,//物品名称
                ItemID = leaseOrder.LID//物品ID
            };

            CustomRabbitClient.MQClient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                        CustomRabbitClient.LeaseOrderSuccessRouteKey, CustomRabbitClient.EXCHANGE_LEASE);

        }


        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="leaseConfig"></param>
        /// <param name="order"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static async void SendMessage(LeaseConfig leaseConfig, LeaseOrder order, LeaseRemindType type)
        {
            string businessModuleId = "LeaseItem";
            string businessNodeId;
            bool sendSMS = false;
            switch (type)
            {
                case LeaseRemindType.WaitLend:
                    //待出借
                    businessNodeId = "LeaseWaitLend";
                    break;
                case LeaseRemindType.WaitRemand:
                    //待归还
                    businessNodeId = "LeaseWaitRemand";
                    break;
                default:
                    return;
            }

            try
            {

                //需支付押金时，预约时间同步为支付时间
                if (leaseConfig.IsOnlyReservation == false && order.PayTime.HasValue)
                {
                    order.ReservationTime = order.PayTime;
                }

                //基础参数字典
                var parameters = new Dictionary<string, string>
            {
                { "LName",order.LName},
                { "Address",leaseConfig.Address},
                { "OrderNo",order.OrderNo},
                { "OrderTime",order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                { "ReservationTime",order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss")},
                //提货截止时间
                { "LeaseLimitTime",order.ReservationTime.Value.AddHours(leaseConfig.DeliveryDeadline).ToString("yyyy-MM-dd HH:mm:ss")},
            };
                if (order.LeaseTime.HasValue)
                {
                    parameters.Add("LeaseTime", order.LeaseTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                }
                if (order.RemandLimitTime.HasValue)
                {
                    parameters.Add("RemandLimitTime", order.RemandLimitTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                }
                //归还时间
                if (order.RemandTime.HasValue)
                {
                    parameters.Add("RemandTime", order.RemandTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                }

                //消息中心V1已下线，跳过微信/短信发送
                try
                {
                    _ = Task.Run(async () =>
                   await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                   {
                       MallId = order.MallID,
                       Module = businessModuleId,
                       Event = businessNodeId,
                       UserAuth = new MessageCenter2.Client.contract.UserAuth()
                       {
                           UserId = order.UID
                       },
                       Order = new MessageCenter2.Client.contract.OrderCollection()
                       {
                           BusinessId = order.OrderNo,
                           //AuthApplyId = authApplyRes.AuthApplyId,
                           RelationId = order.ID.ToString()
                       },
                       Parameters = parameters
                   })
                  );

                }
                catch (Exception)
                {

                }

            }
            catch (Exception ex)
            {
                StringBuilder exceptionStr = new StringBuilder();
                if (leaseConfig != null)
                {
                    exceptionStr.Append("MallID:【" + leaseConfig.MallID + "】；");
                }
                if (order != null)
                {
                    exceptionStr.Append("Order:【" + order.ID + "】【" + order.MallID + "】【" + order.Status.GetDesc() + "】；");
                }
                exceptionStr.Append("错误原因：" + ex.Message);
                await exceptionLogRepo.InsertAsync(new Entity.Logs.ExceptionLog
                {
                    CreateTime = DateTime.Now,
                    Exception = exceptionStr.ToString(),
                    Type = Enum.Logs.BusinessLogType.LeaseException,
                    TypeName = Enum.Logs.BusinessLogType.LeaseException.GetDesc()
                });
            }


        }

        #endregion

        #region 租借数据-bookcount表，LID=0
        /// <summary>
        /// 租借配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<LeaseConfigResponse> UpdateBookStatisticsLID(cancelOrderRequest request)
        {

            var query = BookStatisticsRepo.Filter.Where(e => e.MallID == request.MallID && e.ID == request.OrderNo);
            var update = BookStatisticsRepo.Update.Set(g => g.Count, 0);
            await bookStatisticsRepo.FindOneAndUpdateAsync(query, update);

            //var orderList = await bookStatisticsRepo.GetListAsync(e => e.MallID == request.MallID);

            //foreach (var order in orderList)
            //{
            //    if (order.LID <= 0)
            //    {
            //        var query = BookStatisticsRepo.Filter.Where(e => e.ID == order.ID);
            //        var update = BookStatisticsRepo.Update.Set(g => g.LID, 0);
            //        await bookStatisticsRepo.FindOneAndUpdateAsync(query, update);
            //    }
            //}

            return new LeaseConfigResponse
            {
                Data = null
            };
        }


        #endregion


        #region test
        /// <summary>
        /// test 修改订单状态 (退款失败，手动处理订单状态)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<LeaseConfigResponse> UpdateTestOrderByOrderNo(cancelOrderRequest request)
        {
            var filter = LeaseOrderRepo.Filter.Where(e => e.OrderNo == request.OrderNo && e.MallID == request.MallID);
            //查订单
            var order = await leaseOrderRepo.GetAsync(filter);
            if (order != null && (order.Status == LeaseOrderStatus.RefundFailed || order.Status == LeaseOrderStatus.Refunding))
            {
                order.Status = LeaseOrderStatus.Success;
                order.Log("业务系统", "退款完成，手动处理退款结果：成功", 0, "");
                await leaseOrderRepo.ChangeStatusByOrderNoAsync(order);
            }
            return new LeaseConfigResponse();
        }
        #endregion

        #region update
        /// <summary>
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateLeaseItemOrderInfo(UpdateOrderRequest request)
        {
            //异步处理
            var _ = Task.Run(async () =>
            {
                // Excel文件的URL地址
                // 创建WebClient对象
                WebClient webClient = new WebClient();
                // 下载Excel文件到内存流
                byte[] excelBytes = webClient.DownloadData(request.FileUrl);
                MemoryStream excelStream = new MemoryStream(excelBytes);
                // 使用XSSFWorkbook加载Excel文件
                XSSFWorkbook workbook = new XSSFWorkbook(excelStream);
                // 获取第一个Sheet
                ISheet sheet = workbook.GetSheetAt(0);
                // 遍历Sheet的内容
                for (int row = 1; row < sheet.LastRowNum; row++)
                {
                    IRow excelRow = sheet.GetRow(row);
                    if (excelRow != null)
                    {
                        // 原UserID
                        var userID = excelRow.GetCell(0).ToLong();
                        // 修改后UserID
                        var afterUserID = excelRow.GetCell(1).ToLong();
                        // 手机号
                        var mobile = excelRow.GetCell(2).ToString();
                        // MallID
                        var mallID = excelRow.GetCell(3).ToLong();

                        //查 原UserID 订单
                        var filter = LeaseOrderRepo.Filter.Where(e => e.UID == userID && e.MallID == mallID);
                        //查订单
                        var orderList = await leaseOrderRepo.GetListAsync(filter);
                        if (orderList != null && orderList.Count > 0)
                        {
                            foreach (var order in orderList)
                            {
                                await leaseOrderRepo.FindOneAndUpdateAsync(LeaseOrderRepo.Filter.Where(e => e.ID == order.ID), LeaseOrderRepo.Update
                                    .Set(e => e.UID, afterUserID));
                            }
                        }
                    }
                }
                // 关闭流和释放资源
                excelStream.Close();
                workbook.Close();

            });


            return true;
        }
        #endregion

    }
}
