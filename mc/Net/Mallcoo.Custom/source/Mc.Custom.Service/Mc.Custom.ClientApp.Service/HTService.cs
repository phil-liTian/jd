using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.HT;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HT;
using Mc.Custom.Entity.HT;
using Mc.Custom.Enum.HT;
using Mc.Incentive.Enum;
using Mc.Mall.Code;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 红唐购物中心
    /// </summary>
    public class HTService
    {
        private static AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();

        private HTRechargeLogsRepo _hTRechargeLogsRepo => RepositoryContainer.Resolve<HTRechargeLogsRepo>();

        /// <summary>
        /// 充值列表
        /// </summary>
        /// <param name="Uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<RechargeListModel>>> GetRechargeList(RechargeListRequest rechargeList)
        {
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = rechargeList.MallId,
                    UserID = rechargeList.Uid
                });
                if (cardRes.Code != 1)
                {
                    return new ResponseModel<List<RechargeListModel>>()
                    {
                        Code = 0,
                        Message = cardRes.Message
                    };
                }
                var filter = HTRechargeLogsRepo.Filter.Where(e => e.MallID == rechargeList.MallId && e.UID == rechargeList.Uid && e.CardNo == cardRes.Data.CardNo && (e.Status == HTRechargeStatus.Success || e.Status == HTRechargeStatus.Refunding));
                var sort = HTRechargeLogsRepo.Sort.Descending(e => e.CreateTime).Descending(e => e.UpdateTime);
                var rechargeLogs = await _hTRechargeLogsRepo.GetListAsync(filter, sort: sort, limit: rechargeList.PageSize, skip: (rechargeList.PageIndex - 1) * rechargeList.PageSize);
                List<RechargeListModel> listModels = new List<RechargeListModel>();
                listModels.AddRange(rechargeLogs.Select(s => new RechargeListModel()
                {
                    Amount = s.Amount,
                    RechargeTime = s.CreateTime,
                    PayTime = s.PayTime,
                    Status = s.Status.GetValue()
                }));
                return new ResponseModel<List<RechargeListModel>>()
                {
                    Code = 1,
                    Data = listModels
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel<List<RechargeListModel>>()
                {
                    Code = 0,
                    Data = new List<RechargeListModel>(),
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payOrderDetail"></param>
        /// <param name="Uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<PayOrderDetailModel>> GetPayOrderDetail(PayOrderDetailRequest payOrderDetail, long Uid)
        {
            try
            {

                var res = new ResponseModel<PayOrderDetailModel>();

                var order = await _hTRechargeLogsRepo.GetAsync(e => e.OrderNo == payOrderDetail.OrderNo && e.MallID == payOrderDetail.MallID && e.UID == Uid);//查订单
                if (order == null)
                {
                    res.Code = 0;
                    res.Message = "订单不存在";
                    return res;
                }
                if (order.Status == HTRechargeStatus.Success)
                {
                    res.Data = new PayOrderDetailModel()
                    {
                        Amount = (decimal)order.Amount,
                        PayStatus = 1
                    };
                    res.Message = "充值成功";
                }
                else if (order.Status == HTRechargeStatus.Refunding)
                {
                    res.Data = new PayOrderDetailModel()
                    {
                        PayStatus = 0
                    };
                    res.Message = "充值失败";
                }
                else
                {
                    res.Data = new PayOrderDetailModel()
                    {
                        PayStatus = 0
                    };
                    res.Message = "充值失败";
                }
                return res;

            }
            catch (Exception ex)
            {
                return new ResponseModel<PayOrderDetailModel>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 充值
        /// </summary>
        /// <param name="recharge"></param>
        /// <param name="Uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<RechargeModel>> Recharge(RechargeRequest recharge, long Uid)
        {
            try
            {
                ResponseModel<RechargeModel> responseModel = new ResponseModel<RechargeModel>();
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = recharge.MallID,
                    UserID = Uid
                });
                if (cardRes.Code != 1)
                {
                    responseModel.Code = cardRes.Code;
                    responseModel.Message = cardRes.Message;
                    return responseModel;
                }
                var orderNo = await autoIncrementedRepo.GetSerialNumberWidthMallID("HTRechargeLogs", "OrderNo", recharge.MallID);
                var hTRecharge = new HTRechargeLogs()
                {
                    MallID = recharge.MallID,
                    Amount = recharge.Amount,
                    CardNo = cardRes.Data.CardNo,
                    Mobile = cardRes.Data.Mobile,
                    UID = Uid,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    Status = HTRechargeStatus.WaitPay,
                    OrderNo = "HTWX" + orderNo
                };
                await _hTRechargeLogsRepo.InsertAsync(hTRecharge);
                var logdetails = new List<OrderLogs>() {
                new OrderLogs() {
                    Operation = "业务系统 ---> 用户充值，成功创建充值订单",
                    CreateTime = DateTime.Now,
                    UpdatorID = Uid
                }
            };
                var payOrderRequest = new PayOrderRequest
                {
                    OrderNo = hTRecharge.OrderNo,
                    Amount = (decimal)hTRecharge.Amount,
                    MallId = recharge.MallID,
                    OrderDes = string.Format("微钱包充值{0}元", hTRecharge.Amount),
                    UserId = hTRecharge.UID,
                    ExpireMintues = 15,//订单过期时间
                    PayTarget = 18,//后台配置的值 应用ID
                    ReturnUrl = recharge.CallbackUrl + hTRecharge.OrderNo,
                    CreateTime = DateTime.Now,
                };
                var payResponse = await PayService.Instance.CreatePayOrderAsync(payOrderRequest);
                if (payResponse.Code != 1)
                {
                    logdetails.Add(new OrderLogs()
                    {
                        Operation = $"业务系统 ---> 创建支付中心支付单失败，{payResponse.Message},订单状态变更为:订单关闭",
                        CreateTime = DateTime.Now,
                        UpdatorID = Uid
                    });

                    await _hTRechargeLogsRepo.FindOneAndUpdateAsync(x => x.ID == hTRecharge.ID, x => x.Set(u => u.PayOrderID, hTRecharge.PayOrderID).Set(u => u.Status, HTRechargeStatus.Cancel).Set(u => u.Logs, logdetails));

                    responseModel.Code = payResponse.Code;
                    responseModel.Message = payResponse.Message;
                    return responseModel;
                }
                logdetails.Add(new OrderLogs()
                {
                    Operation = "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                    CreateTime = DateTime.Now,
                    UpdatorID = Uid
                });
                hTRecharge.PayOrderID = payResponse.Data.PayOrderId;
                hTRecharge.Status = HTRechargeStatus.WaitPay;

                await _hTRechargeLogsRepo.FindOneAndUpdateAsync(x => x.ID == hTRecharge.ID, x => x.Set(u => u.PayOrderID, hTRecharge.PayOrderID).Set(u => u.Status, hTRecharge.Status).Set(u => u.Logs, logdetails));

                responseModel.Code = 1;
                responseModel.Message = payResponse.Message;
                responseModel.Data = new RechargeModel()
                {
                    Amount = (decimal)hTRecharge.Amount,
                    OrderID = hTRecharge.ID,
                    OrderNo = hTRecharge.OrderNo,
                    PayOrderID = hTRecharge.PayOrderID
                };
                return responseModel;
            }
            catch (Exception ex)
            {
                return new ResponseModel<RechargeModel>()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 充值回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> AppPayNotifyCallback(AppPayNotify notify)
        {
            try
            {
                var order = await _hTRechargeLogsRepo.GetAsync(e => e.OrderNo == notify.OrderNo && e.PayOrderID == notify.PayOrderId);
                string desc = "";
                if (order == null)
                {
                    desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1}的待支付的订单未找到", notify.OrderNo, notify.PayOrderId);
                    return new Raven.Rpc.IContractModel.ResponseModel<int>
                    {
                        Code = 0,
                        Message = desc
                    };
                }
                
                if (order.Status != HTRechargeStatus.WaitPay)
                {
                    desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, notify.PayOrderId);
                    return new Raven.Rpc.IContractModel.ResponseModel<int>
                    {
                        Code = 1,
                        Message = desc
                    };
                }

                if (order.Amount != (double)notify.Amount)
                {
                    desc = string.Format("支付中心 ---> 支付完成,但订单支付金额{0}不等于订单金额{1}", notify.Amount, order.Amount);
                    order.Logs.Add(new OrderLogs()
                    {
                        Operation = desc,
                        CreateTime = DateTime.Now,
                    });
                    await _hTRechargeLogsRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.Logs, order.Logs));
                    return new Raven.Rpc.IContractModel.ResponseModel<int>
                    {
                        Code = 1,
                        Message = ""
                    };
                }

                var payChannel = (Mc.Mall.Enum.PayType)notify.PayChannel;

                order.Logs.Add(new OrderLogs
                {
                    Operation = "支付中心 ---> 支付完成,订单状态变更为:已支付待充值--->支付方式:" + payChannel.Description(),
                    CreateTime = DateTime.Now
                });

                var u_order =  await _hTRechargeLogsRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.Status == HTRechargeStatus.WaitPay, 
                        x => x.Set(u => u.Status, HTRechargeStatus.PaySuccess));
                if (u_order == null)
                {
                    desc = string.Format("支付中心 ---> 订单号:{0},支付单号:{1},订单状态不是待支付状态", notify.OrderNo, notify.PayOrderId);
                    return new Raven.Rpc.IContractModel.ResponseModel<int>
                    {
                        Code = 1,
                        Message = desc
                    };
                }

                var recharge = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = order.MallID,
                    Method = "MemberCardRecharge",
                    Args = new List<string>() { order.CardNo, order.Amount.ToString(), notify.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss"), "" }
                })).ConfigureAwait(false);

                if (recharge.Code != 1)
                {
                    desc = string.Format("业务系统 ---> 支付完成,但充值失败，订单状态变更为:已支付充值失败--->失败原因:{0}", recharge.Message, payChannel.Description());
                    order.Logs.Add(new OrderLogs
                    {
                        Operation = desc,
                        CreateTime = DateTime.Now
                    });

                    await _hTRechargeLogsRepo.FindOneAndUpdateAsync(HTRechargeLogsRepo.Filter.Where(e => e.ID == order.ID), HTRechargeLogsRepo.Update
                     .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                     .Set(e => e.Status, HTRechargeStatus.Refunding).Set(e => e.Logs, order.Logs)
                     .Set(e => e.PayTime, notify.PaymentTime).Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel).Set(e => e.UpdateTime, DateTime.Now));

                    return new Raven.Rpc.IContractModel.ResponseModel<int>()
                    {
                        Code = 0,
                        Message = desc
                    };
                }
                desc = string.Format("业务系统 ---> 充值成功，订单状态变更为:充值成功");
                order.Logs.Add(new OrderLogs
                {
                    Operation = desc,
                    CreateTime = DateTime.Now,
                });

                await _hTRechargeLogsRepo.FindOneAndUpdateAsync(HTRechargeLogsRepo.Filter.Where(e => e.ID == order.ID), HTRechargeLogsRepo.Update
                    .Set(e => e.PaymentPlatformTradeNo, notify.TransactionId)
                    .Set(e => e.Status, HTRechargeStatus.Success).Set(e => e.Logs, order.Logs)
                    .Set(e => e.PayTime, notify.PaymentTime).Set(e => e.PayChannel, (Mc.Mall.Enum.PayType)notify.PayChannel).Set(e => e.UpdateTime, DateTime.Now));

                return new Raven.Rpc.IContractModel.ResponseModel<int>()
                {
                    Code = 1,
                    Message = ""
                };
            }
            catch (Exception ex)
            {

                return new Raven.Rpc.IContractModel.ResponseModel<int>
                {
                    Code = 0,
                    Message = ex.Message,
                };
            }
        }
        /// <summary>
        /// 获取储值卡账户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<SvcAccountModel>> GetSvcAccount(CommonRequest request)
        {
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest
            {
                ISRealBonus = false,
                MallID = request.MallID,
                UID = request.UID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<SvcAccountModel>
                {
                    Code = 0,
                    Message = userRes.Message
                };
            }

            var svcAccount = new SvcAccountModel
            {
                Avatar = userRes.Data.Avatar,
                CardNo = userRes.Data.CardNo,
                Mobile = userRes.Data.Mobile,
                NickName = userRes.Data.NickName,
                UserName = userRes.Data.UserName ?? userRes.Data.NickName
            };
            // 查询会员储值卡信息
            var svcRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "GetMemberAccount",
                Args = new List<string>() { userRes.Data.Mobile }
            })).ConfigureAwait(false);
            if (svcRes.Code != 1)
            {
                return new ResponseModel<SvcAccountModel>
                {
                    Code = 0,
                    Message = svcRes.Message
                };
            }
            var svcAccountObj = svcRes.Data.ToObject<SvcAccount>();
            var totalAmount = 0D;
            svcAccount.Svcs = new List<SvcItem> { };
            if (svcAccountObj.AmountList != null)
            {
                var exTime = DateTime.Today;
                foreach (var svcObj in svcAccountObj.AmountList)
                {
                    DateTime.TryParseExact(svcObj.LoseDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out exTime);
                    if (exTime >= DateTime.Today)
                    {
                        totalAmount += double.Parse(svcObj.CurValues);
                        svcAccount.Svcs.Add(new SvcItem
                        {
                            Amount = svcObj.CurValues,
                            SvcNo = svcObj.MagCardNo
                        });
                    }
                }
            }
            svcAccount.Amount = totalAmount == 0 ? "0" : totalAmount.ToString("F2");
            if (svcAccountObj.WxAmountList != null && svcAccountObj.WxAmountList.Any())
            {
                svcAccount.WxAmount = svcAccountObj.WxAmountList.Sum(r => r.CurValues.ToDouble());
            }
            return new ResponseModel<SvcAccountModel>
            {
                Data = svcAccount
            };
        }

        /// <summary>
        /// 积分历史记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<BonusRecordModel>>> BonusList(BonusListRequest request, long uID)
        {
            var retList = new List<BonusRecordModel>();
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uID,
                ISRealBonus = false
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel<List<BonusRecordModel>>
                {
                    Data = retList
                };
            }
            // 查询积分明细
            var svcRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.QueryBonusList(new MVip.Contract.Param.GetBonusListParam
            {
                MallID = request.MallID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                QueryMode = new MVip.Contract.Param.QueryMode
                {
                    CardNo = cardRes.Data.RefID,
                    DisplayCardNo = cardRes.Data.CardNo,
                },
                Query = cardRes.Data.RefID,
                QueryType = MVip.Code.Enum.QueryType.CardNo,
            })).ConfigureAwait(false);

            if (svcRes.Code == 1 && svcRes.Data.Details != null)
            {
                retList = svcRes.Data.Details.Select(e => new BonusRecordModel
                {
                    Amount = e.Bonus,
                    BonusType = e.Type,
                    BonusTime = e.TransactionTime
                }).ToList();
            }
            return new ResponseModel<List<BonusRecordModel>>
            {
                Data = retList
            };
        }

        /// <summary>
        /// 储值卡账户及二维码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<SvcAccountQCModel>> SvcAccountQC(SvcQrCodeRequest request, long uID)
        {
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest
            {
                ISRealBonus = false,
                MallID = request.MallID,
                UID = uID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<SvcAccountQCModel>
                {
                    Code = 0,
                    Message = userRes.Message
                };
            }

            var model = new SvcAccountQCModel
            {
                Avatar = userRes.Data.Avatar,
                UserName = userRes.Data.UserName ?? userRes.Data.NickName
            };

            // 查询积分或储值卡余额
            // 查询会员储值卡信息
            var svcRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "GetMemberAccount",
                Args = new List<string>() { userRes.Data.Mobile }
            })).ConfigureAwait(false);
            if (svcRes.Code != 1)
            {
                return new ResponseModel<SvcAccountQCModel>
                {
                    Code = 0,
                    Message = svcRes.Message
                };
            }

            var totalAmount = 0D;
            var svcAccountObj = svcRes.Data.ToObject<SvcAccount>();
            if (svcAccountObj.AmountList != null && request.Type == 1)
            {
                var exTime = DateTime.Today;
                foreach (var svcObj in svcAccountObj.AmountList)
                {
                    DateTime.TryParseExact(svcObj.LoseDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out exTime);
                    if (exTime >= DateTime.Today)
                    {
                        totalAmount += double.Parse(svcObj.CurValues);
                    }
                }
                model.Amount = totalAmount == 0 ? "0" : totalAmount.ToString("F2");
            }
            else if (svcAccountObj.BonusList != null && request.Type == 2)
            {
                totalAmount = svcAccountObj.BonusList.Sum(e => double.Parse(e.CurValues));
                model.Amount = totalAmount == 0 ? "0" : totalAmount.ToString("F2");
            }
            else if (svcAccountObj.WxAmountList != null && svcAccountObj.WxAmountList.Any() && request.Type == 3)
            {
                totalAmount = svcAccountObj.WxAmountList.Sum(r => r.CurValues.ToDouble());
                model.Amount = totalAmount == 0 ? "0" : totalAmount.ToString("F2"); ;
            }
            model.QrCode = await QrCode(request.MallID, userRes.Data.ThirdCardID, type: request.Type);
            return new ResponseModel<SvcAccountQCModel>
            {
                Data = model
            };
        }

        /// <summary>
        /// 储值卡二维码
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<SvcQrCodeModel>> SvcQrCode(SvcQrCodeRequest request, long uID)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uID,
                ISRealBonus = false
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel<SvcQrCodeModel>
                {
                    Code = 0,
                    Message = cardRes.Message
                };
            }

            var qrCode = await QrCode(request.MallID, cardRes.Data.RefID, type: request.Type);
            if (string.IsNullOrEmpty(qrCode))
            {
                return new ResponseModel<SvcQrCodeModel>
                {
                    Code = 0,
                    Message = "获取支付二维码失败"
                };
            }
            return new ResponseModel<SvcQrCodeModel>
            {
                Data = new SvcQrCodeModel
                {
                    QrCode = qrCode
                }
            };
        }

        /// <summary>
        /// 获取二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="notifyUrl"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static async Task<string> QrCode(long mallID, string cardNo, string notifyUrl = "", int type = 1)
        {
            var method = "MagCardPaybarCode";
            if (type == 2)
            {
                method = "CouponPaybarCode";
            }

            if (type == 3)
            {
                method = "MemberPaybarCode";
            }
            // 查询二维码
            var svcRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallID,
                Method = method,
                Args = new List<string>() { cardNo, notifyUrl }
            })).ConfigureAwait(false);
            if (svcRes.Code != 1)
            {
                return "";
            }
            var bars = svcRes.Data.ToObject<BarCode>();
            if (bars != null)
            {
                return bars.barcode;
            }
            return "";
        }


        /// <summary>
        /// 绑定储值卡
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> BindSvcCard(BindSvcCardRequest request, long uID)
        {
            // 储值卡校验
            if (string.IsNullOrEmpty(request.SvcCardData))
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "无效的储值卡"
                };
            }
            var svcs = request.SvcCardData.Split('|');
            if (svcs.Length != 2)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "无效的储值卡"
                };
            }

            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest
            {
                ISRealBonus = false,
                MallID = request.MallID,
                UID = uID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = userRes.Message
                };
            }
            // 绑定储值卡
            var svcBindRes = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
            {
                MallID = request.MallID,
                Method = "MemberBindMagCard",
                Args = new List<string>() { userRes.Data.WXOPenID, userRes.Data.ThirdCardID, svcs[0].Trim(), svcs[1].Trim() }
            })).ConfigureAwait(false);
            if (svcBindRes.Code != 1)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = svcBindRes.Message
                };
            }
            return new ResponseModel { };
        }

    }


    #region 相关涉及的Model
    public class SvcAccount
    {
        /// <summary>
        /// 积分列表
        /// </summary>
        public List<BonusItem> BonusList { get; set; }

        /// <summary>
        /// 储值卡列表
        /// </summary>
        public List<AmountItem> AmountList { get; set; }

        /// <summary>
        /// 微信钱包列表
        /// </summary>
        public List<WxAmountItem> WxAmountList { get; set; }
    }

    public class BonusItem
    {
        public string OperTarget { get; set; }
        public string AccountName { get; set; }
        public string CurValues { get; set; }
        public string Explain { get; set; }
    }

    public class AmountItem
    {
        public string MagCardNo { get; set; }
        public string OrgCode { get; set; }
        public string ShopName { get; set; }
        public string LoseDate { get; set; }
        public string CurValues { get; set; }
        public string Explain { get; set; }
    }

    public class WxAmountItem
    {
        public string OperTarget { get; set; }
        public string AccountName { get; set; }
        public string CurValues { get; set; }
        public string Explain { get; set; }
    }

    public class BarCode
    {
        public string barcode { get; set; }
    }
    #endregion
}
